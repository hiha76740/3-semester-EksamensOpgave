namespace ExhibitionService.FacadeLib.Commands.DTOs.Drafts;

/// <summary>
/// Carries the data needed for the delete exhibition draft operation.
/// </summary>
/// <param name="ExhibitionDraftId">
/// The identifier of the associated exhibition draft.
/// </param>
/// <param name="RowVersion">
/// The concurrency version used to detect a change since the record was read.
/// </param>
public record DeleteExhibitionDraftCommand(Guid ExhibitionDraftId, byte[] RowVersion);
