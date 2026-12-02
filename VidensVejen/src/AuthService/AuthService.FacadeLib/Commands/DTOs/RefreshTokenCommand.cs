namespace AuthService.FacadeLib.Commands.DTOs;

/// <summary>
/// Carries the data needed for the refresh token operation.
/// </summary>
/// <param name="ExpiredAccessToken">
/// The expired access token used by the operation.
/// </param>
/// <param name="RefreshToken">
/// The refresh token used by the operation.
/// </param>
public record RefreshTokenCommand(
    string ExpiredAccessToken,
    string RefreshToken
    );
