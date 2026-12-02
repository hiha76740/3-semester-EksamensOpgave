using GameService.DomainLib.ValueObjects.Drafts;
using GameService.FacadeLib.Commands.DTOs.Drafts;

namespace GameService.ApplicationLib.Mappers;

/// <summary>
/// Maps question draft data between application layers.
/// </summary>
internal static class QuestionDraftMapper
{
    /// <summary>
    /// Maps the input to the corresponding new draft questions.
    /// </summary>
    internal static List<NewQuestionDraft> AsNewDraftQuestions(this List<UpdateQuestionDraftCommand>? commands)
    {
        var questions = new List<NewQuestionDraft>();

        foreach (var questionCommand in commands ?? [])
        {
            var choices = new List<ChoiceDraft>();

            foreach (var choiceCommand in questionCommand.Choices ?? [])
            {
                choices.Add(new ChoiceDraft(
                    choiceCommand.Text,
                    choiceCommand.TextEn,
                    choiceCommand.CorrectAnswer,
                    choiceCommand.Feedback,
                    choiceCommand.FeedbackEn
                    ));
            }

            questions.Add(new NewQuestionDraft(
                questionCommand.Text,
                questionCommand.TextEn,
                choices
                ));
        }

        return questions;
    }
}
