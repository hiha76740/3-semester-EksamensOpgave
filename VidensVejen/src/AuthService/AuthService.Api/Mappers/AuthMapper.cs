using AuthService.FacadeLib.Commands.DTOs;
using VidensVejen.ContractsLib.Requests.AuthService;

namespace AuthService.Api.Mappers;

/// <summary>
/// Maps auth data between application layers.
/// </summary>
internal static class AuthMapper
{
    /// <summary>
    /// Maps the input to the corresponding login command.
    /// </summary>
    internal static LoginUserCommand AsLoginCommand(this LoginUserRequest request)
    {
        var output = new LoginUserCommand(
            request.Email,
            request.Password
            );

        return output;
    }

    /// <summary>
    /// Maps the input to the corresponding refresh command.
    /// </summary>
    internal static RefreshTokenCommand AsRefreshCommand(this RefreshTokenRequest request)
    {
        var output = new RefreshTokenCommand(
            request.AccessToken,
            request.RefreshToken);

        return output;
    }
}
