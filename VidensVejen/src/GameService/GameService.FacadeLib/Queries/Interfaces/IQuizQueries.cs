using GameService.FacadeLib.Queries.DTOs.Quizzes;

namespace GameService.FacadeLib.Queries.Interfaces;

/// <summary>
/// Defines read operations for quiz.
/// </summary>
public interface IQuizQueries
{
    /// <summary>
    /// Retrieves all published quizzes for the request.
    /// </summary>
    /// <returns>
    /// The matching quiz entries.
    /// </returns>
    Task<IReadOnlyList<QuizDto>> GetAllPublishedQuizzes();

    /// <summary>
    /// Retrieves the requested quiz by id.
    /// </summary>
    /// <param name="id">
    /// The identifier used to select the record for get quiz by id.
    /// </param>
    /// <returns>
    /// The resulting quiz, or null if no result is available.
    /// </returns>
    Task<QuizDto?> GetQuizByIdAsync(Guid id);

    /// <summary>
    /// Retrieves the requested quizzes by exhibition.
    /// </summary>
    /// <param name="exhibitionId">
    /// The identifier of the associated exhibition.
    /// </param>
    /// <returns>
    /// The matching quiz entries.
    /// </returns>
    Task<List<QuizDto>> GetQuizzesByExhibitionAsync(Guid exhibitionId);
}
