using VidensVejen.SharedKernelLib.Exceptions;

namespace AuthService.DomainLib.Entities;

/// <summary>
/// Represents a permission that can be assigned to a sign-in account.
/// </summary>
public class AccessPermission
{
    /// <summary>
    /// The unique identifier of this permission.
    /// </summary>
    public AccessPermissionId Id { get; init; } = null!;

    /// <summary>
    /// The display name in Danish.
    /// </summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>
    /// Initializes a permission from the supplied values.
    /// </summary>
    internal AccessPermission(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Permission name could not be set, no value");

        Id = new AccessPermissionId(Guid.NewGuid());
        Name = name;
    }

    private AccessPermission() { }
}
