namespace ImageService.FacadeLib.Commands.DTOs;

/// <summary>
/// Carries the data needed for the delete image operation.
/// </summary>
/// <param name="Id">
/// The identifier used to select the record for delete image.
/// </param>
/// <param name="RowVersion">
/// The concurrency version used to detect a change since the record was read.
/// </param>
public record DeleteImageCommand(Guid Id, byte[] RowVersion);
