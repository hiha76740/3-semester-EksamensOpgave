namespace AuthService.DomainLib.Entities;

/// <summary>
/// Represents the strongly typed identifier of a permission.
/// </summary>
/// <param name="Value">
/// The underlying value of the access permission id.
/// </param>
public record AccessPermissionId(Guid Value);
