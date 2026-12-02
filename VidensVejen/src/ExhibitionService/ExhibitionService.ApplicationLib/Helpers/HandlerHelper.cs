using ExhibitionService.DomainLib.Entities.Drafts;
using ExhibitionService.DomainLib.ValueObjects.Drafts;
using ExhibitionService.DomainLib.ValueObjects.ServiceIds;
using ExhibitionService.FacadeLib.Commands.DTOs.Drafts;

namespace ExhibitionService.ApplicationLib.Helpers;

/// <summary>
/// Represents the handler helper.
/// </summary>
internal static class HandlerHelper
{
    /// <summary>
    /// Performs the apply operation.
    /// </summary>
    internal static void Apply(ExhibitionDraft exhibitionDraft, UpdateExhibitionDraftCommand command)
    {
        ImageId? mascotImageId = null;
        ImageId? frameImageId = null;


        if (command.MascotImageId.HasValue)
        {
            mascotImageId = new ImageId(command.MascotImageId.Value);
        }

        if (command.FrameImageId.HasValue)
        {
            frameImageId = new ImageId(command.FrameImageId.Value);
        }

        var exhibitionTheme = new ExhibitionDraftTheme(mascotImageId, frameImageId, command.FontKey);

        var subjectDrafts = new List<NewSubjectDraft>();

        foreach (var subjectCommand in command.SubjectDrafts ?? [])
        {
            var subjectTheme = new SubjectDraftTheme(subjectCommand.ButtonColor, subjectCommand.TextColor, subjectCommand.Layout);

            var topicDrafts = new List<NewTopicDraft>();

            foreach (var topicCommand in subjectCommand.TopicDrafts ?? [])
            {
                var topicTheme = new TopicDraftTheme(topicCommand.ButtonColor, topicCommand.TextColor);

                topicDrafts.Add(new NewTopicDraft(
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
                    topicCommand.Quote,
                    topicCommand.QuoteEn,
                    topicTheme
                    ));
            }

            subjectDrafts.Add(new NewSubjectDraft(
                subjectCommand.Title,
                subjectCommand.TitleEn,
                subjectCommand.Slug,
                subjectCommand.Description,
                subjectCommand.DescriptionEn,
                subjectCommand.QuizId,
                subjectCommand.QuizDraftId,
                subjectCommand.IsQuiz,
                subjectTheme,
                topicDrafts
                ));
        }

        exhibitionDraft.UpdateExhibitionDraft(
            command.ExhibtionName,
            command.ExhibitionNameEn,
            exhibitionTheme,
            subjectDrafts);
    }
}
