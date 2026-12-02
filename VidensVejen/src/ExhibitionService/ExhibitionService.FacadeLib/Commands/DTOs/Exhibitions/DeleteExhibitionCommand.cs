namespace ExhibitionService.FacadeLib.Commands.DTOs.Exhibitions;

/// <summary>
/// Carries the data needed for the delete exhibition operation.
/// </summary>
/// <param name="ExhibitionId">
/// The identifier of the associated exhibition.
/// </param>
/// <param name="RowVersion">
/// The concurrency version used to detect a change since the record was read.
/// </param>
public record DeleteExhibitionCommand(
    Guid ExhibitionId,
    byte[] RowVersion
    );
