using AuthService.ApplicationLib.Authentication;
using AuthService.ApplicationLib.Repositories;
using AuthService.DomainLib.Enums;
using AuthService.DomainLib.ValueObjects;
using AuthService.FacadeLib.Commands.DTOs;
using AuthService.FacadeLib.Commands.Interfaces;
using VidensVejen.SharedKernelLib.Exceptions;

namespace AuthService.ApplicationLib.Handlers.Authentication;

/// <summary>
/// Validates the supplied credentials and creates authentication tokens.
/// </summary>
/// <param name="authUserRepo">
/// The repository used to retrieve and persist auth user data.
/// </param>
/// <param name="passwordHashService">
/// The password hash service used by the operation.
/// </param>
/// <param name="tokenService">
/// The token service used by the operation.
/// </param>
/// <param name="refreshTokenService">
/// The refresh token service used by the operation.
/// </param>
public class LoginUserHandler(
    IAuthUserRepository authUserRepo,
    IPasswordHashService passwordHashService,
    ITokenService tokenService,
    IRefreshTokenService refreshTokenService
    ) : ILoginUserHandler
{
    async Task<TokenDto?> ILoginUserHandler.HandleAsync(LoginUserCommand command)
    {
        try
        {
            var email = new Email(command.Email);

            var authUser = await authUserRepo.GetAuthUserByEmailAsync(email);

            if (authUser == null)
                return null;

            if (passwordHashService.Verify(command.Password, authUser.PasswordHash) == false)
                return null;

            if (authUser.Status != AuthUserStatus.Active)
                throw new UserNotActivatedException("Unable to log in, user not activated");

            var token = tokenService.CreateToken(authUser);

            var refreshToken = refreshTokenService.GenerateRefreshToken();

            authUser.SetRefreshToken(refreshToken, true);

            await authUserRepo.SaveAsync();

            var dto = new TokenDto(token, refreshToken);

            return dto;
        }
        catch (UserNotActivatedException)
        {
            throw;
        }
        catch (Exception)
        {

            throw;
        }
    }
}
