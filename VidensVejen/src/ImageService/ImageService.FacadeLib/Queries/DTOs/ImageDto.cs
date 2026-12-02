namespace ImageService.FacadeLib.Queries.DTOs;

/// <summary>
/// Carries image data between application layers.
/// </summary>
/// <param name="Id">
/// The identifier used to select the record for image.
/// </param>
/// <param name="StorageKey">
/// The storage key used by the operation.
/// </param>
/// <param name="Extension">
/// The extension used by the operation.
/// </param>
/// <param name="RowVersion">
/// The concurrency version used to detect a change since the record was read.
/// </param>
public record ImageDto(
    Guid Id,
    string StorageKey,
    string Extension,
    byte[] RowVersion
    );
