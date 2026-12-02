using AuthService.FacadeLib.Commands.DTOs;
using AuthService.FacadeLib.Queries.DTOs;
using VidensVejen.ContractsLib.Requests.AuthService;
using VidensVejen.ContractsLib.Responses.AuthService;

namespace AuthService.Api.Mappers;

/// <summary>
/// Maps users data between application layers.
/// </summary>
internal static class UsersMapper
{
    /// <summary>
    /// Maps the input to the corresponding register command.
    /// </summary>
    internal static RegisterUserCommand AsRegisterCommand(this RegisterUserRequest request)
    {
        var output = new RegisterUserCommand(
            request.Firstname,
            request.Surname,
            request.Email,
            request.Password,
            request.PermissionsIds
            );

        return output;
    }

    /// <summary>
    /// Maps the input to the corresponding auth user response.
    /// </summary>
    internal static AuthUserResponse AsAuthUserResponse(this AuthUserDto dto)
    {
        var output = new AuthUserResponse(
            dto.Id,
            dto.Email,
            dto.Permissions.Select(p => new PermissionResponse(p.Id, p.Name)).ToList(),
            dto.RowVersion
            );

        return output;
    }

    /// <summary>
    /// Maps the input to the corresponding update permissions command.
    /// </summary>
    internal static UpdateAuthUserPermissionsCommand AsUpdatePermissionsCommand(this UpdateAuthUserPermissionsRequest request, Guid id)
    {
        var output = new UpdateAuthUserPermissionsCommand(
            id,
            request.PermissionsIds,
            request.RowVersion
            );

        return output;
    }

    /// <summary>
    /// Maps the input to the corresponding email command.
    /// </summary>
    internal static UpdateAuthUserEmailCommand AsEmailCommand(this UpdateAuthUserEmailRequest request, Guid id)
    {
        var output = new UpdateAuthUserEmailCommand(
            id,
            request.Email,
            request.RowVersion
            );

        return output;
    }

    /// <summary>
    /// Maps the input to the corresponding email response.
    /// </summary>
    internal static UserEmailResponse AsEmailResponse(this AuthUserEmailDto dto)
    {
        var output = new UserEmailResponse(
            dto.Email,
            dto.RowVersion
            );

        return output;
    }

    /// <summary>
    /// Maps the input to the corresponding password command.
    /// </summary>
    internal static UpdateAuthUserPasswordCommand AsPasswordCommand(this UpdateAuthUserPasswordRequest request, Guid id)
    {
        var output = new UpdateAuthUserPasswordCommand(
            id,
            request.Password,
            request.OldPassword,
            request.RowVersion
            );

        return output;
    }

    /// <summary>
    /// Maps the input to the corresponding delete command.
    /// </summary>
    internal static DeleteAuthUserCommand AsDeleteCommand(this DeleteUserRequest request, Guid id)
    {
        var output = new DeleteAuthUserCommand(
            id,
            request.RowVersion
            );

        return output;
    }
}
