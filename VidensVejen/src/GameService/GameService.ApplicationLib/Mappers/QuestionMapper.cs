using GameService.DomainLib.ValueObjects.Quizzes;
using GameService.FacadeLib.Commands.DTOs.Quizzes;

namespace GameService.ApplicationLib.Mappers;

/// <summary>
/// Maps question data between application layers.
/// </summary>
internal static class QuestionMapper
{
    /// <summary>
    /// Maps the input to the corresponding new questions.
    /// </summary>
    internal static List<NewQuestion> AsNewQuestions(this List<PublishQuestionCommand> commands)
    {
        var questions = new List<NewQuestion>();

        foreach (var questionCommand in commands)
        {
            var choices = new List<Choice>();

            foreach (var choiceCommand in questionCommand.Choices)
            {
                choices.Add(new Choice(
                    choiceCommand.Text,
                    choiceCommand.TextEn,
                    choiceCommand.CorrectAnswer,
                    choiceCommand.Feedback,
                    choiceCommand.FeedbackEn
                    ));
            }

            questions.Add(new NewQuestion(
                questionCommand.Text,
                questionCommand.TextEn,
                choices
                ));
        }

        return questions;
    }
}
