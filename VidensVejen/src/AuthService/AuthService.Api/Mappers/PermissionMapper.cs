using AuthService.FacadeLib.Queries.DTOs;
using VidensVejen.ContractsLib.Responses.AuthService;

namespace AuthService.Api.Mappers;

/// <summary>
/// Maps permission data to the shared response contract.
/// </summary>
internal static class PermissionMapper
{
    /// <summary>
    /// Maps the application data to its public response contract.
    /// </summary>
    internal static PermissionResponse AsResponse(this AccessPermissionDto dto)
    {
        var output = new PermissionResponse(
            dto.Id,
            dto.Name
            );

        return output;
    }
}
