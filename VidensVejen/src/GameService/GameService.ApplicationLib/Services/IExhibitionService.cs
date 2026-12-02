using GameService.DomainLib.Entities.Quizzes;

namespace GameService.ApplicationLib.Services;

/// <summary>
/// Defines operations for exhibition and exhibition draft management.
/// </summary>
public interface IExhibitionService
{
    /// <summary>
    /// Checks whether the quiz is referenced by an exhibition.
    /// </summary>
    /// <param name="quizId">
    /// The identifier of the associated quiz.
    /// </param>
    /// <returns>
    /// True if the quiz is referenced by an exhibition; otherwise, false.
    /// </returns>
    Task<bool> QuizInUseAsync(QuizId quizId);
}
