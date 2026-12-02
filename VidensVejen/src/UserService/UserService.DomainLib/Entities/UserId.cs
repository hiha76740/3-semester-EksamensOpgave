namespace UserService.DomainLib.Entities;

/// <summary>
/// Represents the strongly typed identifier of a user.
/// </summary>
/// <param name="Value">
/// The underlying value of the user id.
/// </param>
public record UserId(Guid Value);
