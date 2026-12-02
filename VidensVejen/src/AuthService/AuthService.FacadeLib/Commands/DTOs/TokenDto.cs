namespace AuthService.FacadeLib.Commands.DTOs;

/// <summary>
/// Carries token data between application layers.
/// </summary>
/// <param name="AccessToken">
/// The access token used by the operation.
/// </param>
/// <param name="RefreshToken">
/// The refresh token used by the operation.
/// </param>
public record TokenDto(string AccessToken, string RefreshToken);
