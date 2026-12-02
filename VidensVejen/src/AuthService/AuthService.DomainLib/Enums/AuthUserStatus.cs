namespace AuthService.DomainLib.Enums;

/// <summary>
/// Represents the auth user status.
/// </summary>
public enum AuthUserStatus
{
    /// <summary>
    /// The account is active and can sign in.
    /// </summary>
    Active,
    /// <summary>
    /// The account is waiting for activation.
    /// </summary>
    Pending
}
