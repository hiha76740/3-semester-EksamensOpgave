namespace ImageService.FacadeLib.Queries.DTOs;

/// <summary>
/// Carries image file name data between application layers.
/// </summary>
/// <param name="FileName">
/// The file name used by the operation.
/// </param>
public record ImageFileNameDto(
    string FileName
    );
