namespace GameService.FacadeLib.Commands.DTOs.Quizzes;

/// <summary>
/// Carries the data needed for the delete quiz operation.
/// </summary>
/// <param name="DraftId">
/// The identifier of the associated draft.
/// </param>
/// <param name="RowVersion">
/// The concurrency version used to detect a change since the record was read.
/// </param>
public record DeleteQuizCommand(Guid DraftId, byte[] RowVersion);
