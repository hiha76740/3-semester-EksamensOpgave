using GameService.DomainLib.Entities.Quizzes;
using GameService.DomainLib.ValueObjects;
using GameService.DomainLib.ValueObjects.Sessions;
using VidensVejen.SharedKernelLib.Exceptions;

namespace GameService.DomainLib.Entities.Sessions;

/// <summary>
/// Tracks the guest’s answers and completion of a quiz session.
/// </summary>
public class GameSession
{
    /// <summary>
    /// The unique identifier of this quiz session.
    /// </summary>
    public GameSessionId Id { get; init; } = null!;
    /// <summary>
    /// The identifier of the associated published quiz.
    /// </summary>
    public QuizId QuizId { get; init; } = null!;

    /// <summary>
    /// The time when the quiz session was completed.
    /// </summary>
    public DateTime? CompletedAt { get; private set; }

    /// <summary>
    /// The answers associated with this quiz session.
    /// </summary>
    public IReadOnlyList<SessionAnswer> Answers => _answers.AsReadOnly();

    private readonly List<SessionAnswer> _answers = [];

    /// <summary>
    /// Creates a new session for the specified quiz.
    /// </summary>
    /// <param name="quiz">
    /// The quiz used by the operation.
    /// </param>
    /// <returns>
    /// The resulting game session.
    /// </returns>
    public static GameSession Start(Quiz quiz)
    {
        var session = new GameSession(quiz.Id);

        return session;
    }

    /// <summary>
    /// Records the choice for a question and computes the feedback for that answer.
    /// </summary>
    /// <param name="quiz">
    /// The quiz used by the operation.
    /// </param>
    /// <param name="questionId">
    /// The identifier of the associated question.
    /// </param>
    /// <param name="choiceIndex">
    /// The choice index used by the operation.
    /// </param>
    /// <returns>
    /// The resulting answer result.
    /// </returns>
    /// <exception cref="DomainException">
    /// The question has already been answered or the choice index is outside the available range.
    /// </exception>
    /// <exception cref="NotFoundException">
    /// The question does not belong to the quiz.
    /// </exception>
    public AnswerResult Answer(Quiz quiz, Guid questionId, int choiceIndex)
    {
        var question = quiz.Questions.FirstOrDefault(q => q.Id.Value == questionId)
            ?? throw new NotFoundException("Question was not found in the quiz");

        if (_answers.Any(a => a.QuestionId == questionId))
            throw new DomainException("The question has already been answered");

        if (choiceIndex < 0 || choiceIndex >= question.Choices.Count)
            throw new DomainException("Choice could not be found");

        var isCorrect = question.Choices[choiceIndex].IsCorrect;

        _answers.Add(new SessionAnswer(questionId, choiceIndex, isCorrect));

        var correctChoice = question.Choices.First(c => c.IsCorrect);

        var feedback = question.Choices[choiceIndex].Feedback;
        var feedbackEn = question.Choices[choiceIndex].FeedbackEn;

        return new AnswerResult(isCorrect, feedback, feedbackEn, correctChoice.Text, correctChoice.TextEn);
    }

    /// <summary>
    /// Completes the session and calculates the score from the recorded answers.
    /// </summary>
    /// <param name="quiz">
    /// The quiz used by the operation.
    /// </param>
    /// <returns>
    /// The resulting session score.
    /// </returns>
    /// <exception cref="DomainException">
    /// The session is complete or at least one question remains unanswered.
    /// </exception>
    public SessionScore Finish(Quiz quiz)
    {
        if (CompletedAt != null)
            throw new DomainException("The session is already finished");

        if (_answers.Count != quiz.Questions.Count)
            throw new DomainException("All questions must be answered before the session can be finished");

        CompletedAt = DateTime.UtcNow;

        var correctCount = _answers.Count(a => a.IsCorrect);

        return new SessionScore(correctCount, quiz.Questions.Count);
    }

    private GameSession(QuizId quizId)
    {
        Id = new GameSessionId(Guid.NewGuid());
        QuizId = quizId;
    }

    // EF Core constructor
    private GameSession() { }
}
