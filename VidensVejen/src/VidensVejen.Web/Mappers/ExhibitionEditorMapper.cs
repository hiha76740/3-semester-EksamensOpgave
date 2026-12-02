using VidensVejen.ContractsLib.Requests.ExhibitionService.Drafts;
using VidensVejen.ContractsLib.Requests.ExhibitionService.Exhibitions;
using VidensVejen.Web.Models.Exhibitions;

namespace VidensVejen.Web.Mappers;

/// <summary>
/// Maps exhibition editor data between application layers.
/// </summary>
internal static class ExhibitionEditorMapper
{
    /// <summary>
    /// Builds the draft request from the supplied data.
    /// </summary>
    internal static UpdateExhibitionDraftRequest BuildDraftRequest(ExhibitionInputModel input, Guid? mascotImageId, Guid? frameImageId, bool preserveSlug)
    {
        return new UpdateExhibitionDraftRequest(
            input.ExhibitionName,
            input.ExhibitionNameEn,
            mascotImageId,
            frameImageId,
            input.FontKey,
            input.Subjects
            .Select(subject => new UpdateSubjectDraftRequest(
                Guid.Empty,
                subject.Title,
                subject.TitleEn,
                GetSubjectSlug(subject, preserveSlug),
                subject.Description,
                subject.DescriptionEn,
                subject.QuizId,
                subject.QuizDraftId,
                subject.IsQuiz,
                subject.ButtonColor,
                subject.TextColor,
                subject.Topics.Select(topic => new UpdateTopicDraftRequest(
                    topic.Title,
                    topic.TitleEn,
                    topic.Description,
                    topic.DescriptionEn,
                    topic.Body,
                    topic.BodyEn,
                    topic.CalloutLabel,
                    topic.CalloutLabelEn,
                    topic.CalloutText,
                    topic.CalloutTextEn,
                    topic.Quote,
                    topic.QuoteEn,
                    topic.ButtonColor,
                    topic.TextColor
                )).ToList(),
                subject.Layout
            )).ToList(),
            input.RowVersion
        );
    }

    /// <summary>
    /// Builds the publication request from the supplied data.
    /// </summary>
    internal static PublishExhibitionRequest BuildPublicationRequest(
        Guid draftId, ExhibitionInputModel input, Guid mascotImageId, Guid frameImageId, bool preserveSlug)
    {
        return new PublishExhibitionRequest(
            draftId,
            input.ExhibitionName,
            input.ExhibitionNameEn,
            mascotImageId,
            frameImageId,
            input.FontKey,
            input.Subjects.Select(s => new PublishSubjectRequest(
                s.Title,
                s.TitleEn,
                GetSubjectSlug(s, preserveSlug),
                s.Description,
                s.DescriptionEn,
                s.ButtonColor,
                s.TextColor,
                s.IsQuiz ? s.QuizId : null,
                s.IsQuiz ? [] : s.Topics.Select(t => new PublishTopicRequest(
                    t.Title,
                    t.TitleEn,
                    t.Description,
                    t.DescriptionEn,
                    t.Body,
                    t.BodyEn,
                    t.CalloutLabel,
                    t.CalloutLabelEn,
                    t.CalloutText,
                    t.CalloutTextEn,
                    t.Quote,
                    t.QuoteEn,
                    t.ButtonColor,
                    t.TextColor
                )).ToList(),
                s.Layout
            )).ToList(),
            input.RowVersion
        );
    }

    private static string GetSubjectSlug(ExhibitionSubjectInputModel subject, bool preserveSlug)
    {
        if (preserveSlug && !string.IsNullOrWhiteSpace(subject.Slug))
        {
            return subject.Slug;
        }

        return subject.Title.ToLowerInvariant();
    }
}
