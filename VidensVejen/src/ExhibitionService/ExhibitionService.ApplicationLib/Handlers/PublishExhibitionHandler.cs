using ExhibitionService.ApplicationLib.Repositories;
using ExhibitionService.ApplicationLib.Services;
using ExhibitionService.FacadeLib.Commands.Interfaces;
using Microsoft.Extensions.Logging;
using VidensVejen.SharedKernelLib.Exceptions;
using VidensVejen.BuildingBlocksLib.UnitOfWork;
using ExhibitionService.FacadeLib.Commands.DTOs.Exhibitions;
using ExhibitionService.DomainLib.Entities.Drafts;
using ExhibitionService.DomainLib.Entities.Exhibitions;
using ExhibitionService.DomainLib.ValueObjects.Exhibitions;
using ExhibitionService.DomainLib.ValueObjects.ServiceIds;
using ExhibitionService.DomainLib.ValueObjects.Drafts;

namespace ExhibitionService.ApplicationLib.Handlers;

/// <summary>
/// Publishes exhibitions and applies published revisions.
/// </summary>
/// <param name="exhibitionRepo">
/// The repository used to persist and retrieve exhibitions.
/// </param>
/// <param name="exhibitionDraftRepo">
/// The repository used to retrieve and delete exhibition drafts.
/// </param>
/// <param name="imageService">
/// The service used to verify exhibition theme images.
/// </param>
/// <param name="logger">
/// The logger used to record publication operations and errors.
/// </param>
/// <param name="unitOfWork">
/// The unit of work used to save exhibition revision changes.
/// </param>
public class PublishExhibitionHandler(
    IExhibitionRepository exhibitionRepo,
    IExhibitionDraftRepository exhibitionDraftRepo,
    IImageService imageService,
    ILogger<PublishExhibitionHandler> logger,
    IUnitOfWork unitOfWork) : IPublishExhibitionHandler
{
    Task IPublishExhibitionHandler.HandleAsync(PublishExhibitionCommand command)
    {
        return SavePublicationAsync(command, null, null);
    }

    async Task IPublishExhibitionHandler.PublishRevisionAsync(Guid draftId, PublishExhibitionCommand command)
    {
        var draft = await exhibitionDraftRepo.GetExhibitionDraftByIdAsync(new ExhibitionDraftId(draftId))
            ?? throw new NotFoundException("Exhibition draft was not found.");

        if (draft.SourceExhibitionId == null)
        {
            throw new DomainException("This draft does not revise a published exhibition.");
        }

        var sourceId = new ExhibitionId(draft.SourceExhibitionId.Value);
        var exhibition = await exhibitionRepo.GetExhibitionById(sourceId)
            ?? throw new NotFoundException("The original exhibition was not found.");

        if (draft.SourceRowVersion == null ||
            !exhibition.RowVersion.AsSpan().SequenceEqual(draft.SourceRowVersion))
        {
            throw new ConcurrencyConflictException("The original exhibition has changed. Create a new revision from the current version.");
        }

        if (command.DraftRowVersion == null ||
            !draft.RowVersion.AsSpan().SequenceEqual(command.DraftRowVersion))
        {
            throw new ConcurrencyConflictException("The exhibition draft has changed.");
        }

        await SavePublicationAsync(command, exhibition, draft);
    }

    private async Task SavePublicationAsync(PublishExhibitionCommand command, Exhibition? original, ExhibitionDraft? revisionDraft)
    {
        try
        {
            if (logger.IsEnabled(LogLevel.Information))
                logger.LogInformation("Beginning to publish exhibition with name {ExhibitionName}", command.ExhibtionName);

            var mascotId = new ImageId(command.MascotImageId);

            var frameId = new ImageId(command.FrameImageId);

            if (logger.IsEnabled(LogLevel.Information))
                logger.LogInformation("Checking for mascot image in ImageService: {MascotId}", mascotId.Value);

            var mascotExists = await imageService.ExistsAsync(mascotId);

            if (logger.IsEnabled(LogLevel.Information))
                logger.LogInformation("Checking for frame image in ImageService: {FrameId}", frameId.Value);

            var frameExists = await imageService.ExistsAsync(frameId);

            if (mascotExists == false)
                throw new InvalidOperationException("Creation aborted, Mascot image not found");

            if (frameExists == false)
                throw new InvalidOperationException("Creation aborted, frame image not found");


            var subjects = new List<NewSubject>();

            foreach (var subjectCommand in command.Subjects)
            {
                var subjectTheme = new SubjectTheme(subjectCommand.ButtonColor, subjectCommand.TextColor, subjectCommand.Layout);

                var topics = new List<NewTopic>();

                foreach (var topicCommand in subjectCommand.Topics)
                {
                    var topicTheme = new TopicTheme(topicCommand.ButtonColor, topicCommand.TextColor);

                    topics.Add(new NewTopic(
                        topicCommand.Title,
                        topicCommand.TitleEn,
                        topicCommand.Description,
                        topicCommand.DescriptionEn,
                        topicCommand.Body,
                        topicCommand.BodyEn,
                        topicCommand.CalloutLabel,
                        topicCommand.CalloutLabelEn,
                        topicCommand.CalloutText,
                        topicCommand.CalloutTextEn,
                        topicCommand.Qoute,
                        topicCommand.QouteEn,
                        topicTheme
                        ));
                }

                subjects.Add(new NewSubject(
                    subjectCommand.Title,
                    subjectCommand.TitleEn,
                    subjectCommand.Slug,
                    subjectCommand.Description,
                    subjectCommand.DescriptionEn,
                    subjectCommand.QuizId,
                    subjectTheme,
                    topics));
            }

            var exhibitionId = original?.Id ?? new ExhibitionId(command.Id);


            var exhibitionTheme = new ExhibitionTheme(mascotId, frameId, command.FontKey);

            var exhibition = Exhibition.Create(
                exhibitionId,
                command.ExhibtionName,
                command.ExhibitionNameEn,
                exhibitionTheme,
                subjects);

            if (logger.IsEnabled(LogLevel.Information))
                logger.LogInformation("Exhibition created with id: {ExhibitionId}", exhibition.Id.Value);

            if (original != null && revisionDraft != null)
            {
                original.ApplyRevision(exhibition);
                exhibitionDraftRepo.Delete(revisionDraft);
                await unitOfWork.SaveChangesAsync();
            }
            else
            {
                await exhibitionRepo.AddAsync(exhibition);
                await exhibitionRepo.SaveAsync();
            }

            if (logger.IsEnabled(LogLevel.Information))
                logger.LogInformation("Exhibition {Id} saved in database successfully", exhibition.Id.Value);
        }
        catch (Exception ex)
        {
            if (logger.IsEnabled(LogLevel.Error))
            {
                logger.LogError("Error {ErrorMessage}", ex.Message);

                if (ex.InnerException != null)
                    logger.LogError("InnerException Error {Error}", ex.InnerException.Message);
            }

            throw;
        }
    }
}
