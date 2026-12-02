using VidensVejen.ContractsLib.Requests.GameService.Drafts;
using VidensVejen.ContractsLib.Requests.GameService.Quizzes;
using VidensVejen.ContractsLib.Responses.GameService.Drafts;
using VidensVejen.ContractsLib.Responses.GameService.Quizzies;

namespace VidensVejen.Web.ServicesInterfaces;

/// <summary>
/// Defines operations for quiz and quiz draft management.
/// </summary>
public interface IQuizService
{
    /// <summary>
    /// Publishes the event to the specified topic.
    /// </summary>
    /// <param name="draftId">
    /// The draft to publish.
    /// </param>
    /// <param name="quiz">
    /// The quiz used by the operation.
    /// </param>
    /// <returns>
    /// The resulting quiz id response.
    /// </returns>
    Task<QuizIdResponse> PublishAsync(Guid draftId, PublishQuizRequest quiz);

    /// <summary>
    /// Creates an empty quiz draft and returns its identifier.
    /// </summary>
    Task<Guid> CreateDraftAsync();

    /// <summary>
    /// Replaces the editable contents of a quiz draft.
    /// </summary>
    Task SaveDraftAsync(Guid draftId, UpdateQuizDraftRequest quiz);

    /// <summary>
    /// Gets the drafts available to the current user.
    /// </summary>
    Task<IReadOnlyList<QuizDraftResponse>> GetDraftsAsync();

    /// <summary>
    /// Gets the published quizzes available for administration.
    /// </summary>
    Task<IReadOnlyList<QuizResponse>> GetPublishedAsync();

    /// <summary>
    /// Gets the published quizzes that the kiosk lists for an exhibition.
    /// </summary>
    Task<IReadOnlyList<QuizResponse>> GetPublishedForExhibitionAsync(Guid exhibitionId);

    /// <summary>
    /// Gets the contents of an existing draft.
    /// </summary>
    Task<QuizDraftResponse> GetDraftAsync(Guid id);

    /// <summary>
    /// Gets the contents of a published quiz.
    /// </summary>
    Task<QuizResponse> GetPublishedAsync(Guid id);

    /// <summary>
    /// Deletes an unpublished draft.
    /// </summary>
    Task DeleteDraftAsync(Guid id, DeleteQuizDraftRequest request);

    /// <summary>
    /// Deletes a published quiz.
    /// </summary>
    Task DeletePublishedAsync(Guid id, DeleteQuizRequest request);
}
