using UserService.FacadeLib.Commands.DTOs;
using UserService.FacadeLib.Queries.DTOs;
using VidensVejen.ContractsLib.Events;
using VidensVejen.ContractsLib.Requests.UserService;
using VidensVejen.ContractsLib.Responses.UserService;

namespace UserService.Api.Mappers;

/// <summary>
/// Maps user data between application layers.
/// </summary>
internal static class UserMapper
{
    /// <summary>
    /// Maps the application data to its public response contract.
    /// </summary>
    internal static UserResponse AsResponse(this UserDto dto)
    {
        var output = new UserResponse(
            dto.Id,
            dto.Firstname,
            dto.Surname,
            dto.Email,
            dto.RowVersion
            );

        return output;
    }

    /// <summary>
    /// Maps the input to the corresponding create command.
    /// </summary>
    internal static CreateUserCommand AsCreateCommand(this UserRegisteredIntegrationEvent integrationEvent)
    {
        var output = new CreateUserCommand(
            integrationEvent.UserId,
            integrationEvent.Firstname,
            integrationEvent.Surname,
            integrationEvent.Email
            );

        return output;
    }

    /// <summary>
    /// Maps the input to the corresponding update command.
    /// </summary>
    internal static UpdateUserCommand AsUpdateCommand(this UpdateUserRequest request, Guid id)
    {
        var output = new UpdateUserCommand(
            id,
            request.Firstname,
            request.Surname,
            request.RowVersion
            );

        return output;
    }
}
