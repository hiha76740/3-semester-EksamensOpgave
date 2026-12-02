namespace ImageService.FacadeLib.Queries.DTOs;

/// <summary>
/// Carries image url components data between application layers.
/// </summary>
/// <param name="StorageKey">
/// The storage key used by the operation.
/// </param>
/// <param name="Extension">
/// The extension used by the operation.
/// </param>
public record ImageUrlComponentsDto(
    string StorageKey,
    string Extension
    );
