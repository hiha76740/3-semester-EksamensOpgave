namespace VidensVejen.ContractsLib.Responses.AuthService;

/// <summary>
/// Identifies an assignable permission by its ID and name.
/// </summary>
/// <param name="Id">
/// The identifier of the permission.
/// </param>
/// <param name="Name">
/// The permission name used in authorization checks.
/// </param>
/// <example>
/// {
///     "id": "123e4567-e89b-42d3-a456-426614174011",
///     "name": "User.Read"
/// }
/// </example>
public record PermissionResponse(
    Guid Id,
    string Name
    )
{
    /// <summary>
    /// The identifier of the permission.
    /// </summary>
    public Guid Id { get; init; } = Id;

    /// <summary>
    /// The permission name used in authorization checks.
    /// </summary>
    public string Name { get; init; } = Name;
}
