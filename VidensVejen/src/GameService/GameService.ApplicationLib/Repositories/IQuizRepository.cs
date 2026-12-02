using GameService.DomainLib.Entities.Quizzes;
using GameService.DomainLib.ValueObjects;

namespace GameService.ApplicationLib.Repositories;

/// <summary>
/// Defines persistence operations for quiz.
/// </summary>
public interface IQuizRepository
{
    /// <summary>
    /// Adds the quiz to the store.
    /// </summary>
    /// <param name="quiz">
    /// The quiz used by the operation.
    /// </param>
    /// <returns>
    /// A task that completes when the operation finishes.
    /// </returns>
    Task AddAsync(Quiz quiz);

    /// <summary>
    /// Removes the quiz from the store.
    /// </summary>
    /// <param name="quiz">
    /// The quiz used by the operation.
    /// </param>
    void Delete(Quiz quiz);

    /// <summary>
    /// Retrieves the records associated with the supplied exhibition.
    /// </summary>
    /// <param name="id">
    /// The identifier used to select the record for get all for exhibition.
    /// </param>
    /// <returns>
    /// The matching quiz entries.
    /// </returns>
    Task<IReadOnlyList<Quiz>> GetAllForExhibitionAsync(ExhibitionId id);

    /// <summary>
    /// Retrieves the requested quiz by id.
    /// </summary>
    /// <param name="id">
    /// The identifier used to select the record for get quiz by id.
    /// </param>
    /// <returns>
    /// The resulting quiz, or null if no result is available.
    /// </returns>
    Task<Quiz?> GetQuizByIdAsync(QuizId id);

    /// <summary>
    /// Persists the pending changes.
    /// </summary>
    /// <returns>
    /// A task that completes when the operation finishes.
    /// </returns>
    Task SaveAsync();

    /// <summary>
    /// Sets the expected version used to detect concurrent updates.
    /// </summary>
    /// <param name="quiz">
    /// The quiz used by the operation.
    /// </param>
    /// <param name="rowVersion">
    /// The concurrency version used to detect a change since the record was read.
    /// </param>
    void SetOriginalRowVersion(Quiz quiz, byte[] rowVersion);
}
