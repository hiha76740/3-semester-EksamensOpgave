namespace GameService.FacadeLib.Commands.DTOs.Drafts;

/// <summary>
/// Carries the data needed for the delete quiz draft operation.
/// </summary>
/// <param name="DraftId">
/// The identifier of the associated draft.
/// </param>
/// <param name="RowVersion">
/// The concurrency version used to detect a change since the record was read.
/// </param>
public record DeleteQuizDraftCommand(Guid DraftId, byte[] RowVersion);
