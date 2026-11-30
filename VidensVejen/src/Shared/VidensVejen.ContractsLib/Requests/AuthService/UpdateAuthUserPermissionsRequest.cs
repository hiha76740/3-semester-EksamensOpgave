namespace VidensVejen.ContractsLib.Requests.AuthService;

/// <summary>
/// Supplies the replacement permissions and the expected account version.
/// </summary>
/// <param name="PermissionsIds">
/// The IDs of the permissions to assign to the account.
/// </param>
/// <param name="RowVersion">
/// The version of the permission returned by the API, used for optimistic concurrency. JSON uses Base64.
/// </param>
/// <example>
/// {
///     "permissionsIds": [
///         "123e4567-e89b-42d3-a456-426614174011"
///     ],
///     "permissionIds": [
///         "123e4567-e89b-42d3-a456-426614174011"
///     ],
///     "rowVersion": "AAAAAAAAB9E="
/// }
/// </example>
public record UpdateAuthUserPermissionsRequest(List<Guid> PermissionsIds, byte[] RowVersion)
{
    /// <summary>
    /// The IDs of the permissions to assign to the account.
    /// </summary>
    public List<Guid> PermissionIds { get; init; } = PermissionsIds;

    /// <summary>
    /// The version of the permission returned by the API, used for optimistic concurrency. JSON uses Base64.
    /// </summary>
    public byte[] RowVersion { get; init; } = RowVersion;
}
