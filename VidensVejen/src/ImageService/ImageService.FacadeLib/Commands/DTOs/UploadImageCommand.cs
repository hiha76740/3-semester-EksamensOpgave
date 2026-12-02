namespace ImageService.FacadeLib.Commands.DTOs;

/// <summary>
/// Carries the data needed for the upload image operation.
/// </summary>
/// <param name="Content">
/// The serialized integration event payload.
/// </param>
/// <param name="Extension">
/// The extension used by the operation.
/// </param>
public record UploadImageCommand(
    Stream Content,
    string Extension);
