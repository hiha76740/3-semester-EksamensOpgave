namespace AuthService.DomainLib.Entities;

/// <summary>
/// Represents the strongly typed identifier of a sign-in account.
/// </summary>
/// <param name="Value">
/// The underlying value of the auth user id.
/// </param>
public record AuthUserId(Guid Value);
