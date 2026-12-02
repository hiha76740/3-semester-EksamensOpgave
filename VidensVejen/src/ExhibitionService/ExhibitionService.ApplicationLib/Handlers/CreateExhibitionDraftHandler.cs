using ExhibitionService.ApplicationLib.Repositories;
using ExhibitionService.FacadeLib.Commands.Interfaces;
using VidensVejen.SharedKernelLib.Exceptions;
using ExhibitionService.ApplicationLib.Helpers;
using ExhibitionService.FacadeLib.Commands.DTOs.Drafts;
using ExhibitionService.DomainLib.Entities.Drafts;
using ExhibitionService.DomainLib.ValueObjects.Exhibitions;
using ExhibitionService.FacadeLib.Queries.DTOs.Drafts;

namespace ExhibitionService.ApplicationLib.Handlers;

/// <summary>
/// Creates an empty exhibition draft and returns its identifier.
/// </summary>
/// <param name="exhibitionDraftRepo">
/// The repository used to retrieve and persist exhibition draft data.
/// </param>
/// <param name="exhibitionRepo">
/// The repository used to retrieve and persist exhibition data.
/// </param>
public class CreateExhibitionDraftHandler(
    IExhibitionDraftRepository exhibitionDraftRepo,
    IExhibitionRepository exhibitionRepo) : ICreateExhibitionDraftHandler
{
    Task<Guid> ICreateExhibitionDraftHandler.HandleAsync()
    {
        return SaveAsync(ExhibitionDraft.Create());
    }

    async Task<RevisionDto> ICreateExhibitionDraftHandler.CreateRevisionAsync(UpdateExhibitionDraftCommand command)
    {
        var id = new ExhibitionId(command.Id);

        var exhibition = await exhibitionRepo.GetExhibitionById(id)
            ?? throw new NotFoundException("Exhibition was not found.");

        if (!exhibition.RowVersion.AsSpan().SequenceEqual(command.RowVersion))
        {
            throw new ConcurrencyConflictException("The published exhibition has changed.");
        }

        var draft = ExhibitionDraft.CreateRevision(exhibition.Id, exhibition.RowVersion);

        HandlerHelper.Apply(draft, command);

        var draftId = await SaveAsync(draft);

        return new RevisionDto(draftId, draft.RowVersion);
    }

    private async Task<Guid> SaveAsync(ExhibitionDraft exhibitionDraft)
    {
        await exhibitionDraftRepo.AddAsync(exhibitionDraft);
        await exhibitionDraftRepo.SaveAsync();

        return exhibitionDraft.Id.Value;
    }
}
