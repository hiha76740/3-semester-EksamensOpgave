using AuthService.DomainLib.Enums;
using AuthService.DomainLib.ValueObjects;
using VidensVejen.SharedKernelLib.Exceptions;

namespace AuthService.DomainLib.Entities;

/// <summary>
/// Represents a sign-in account with credentials, status and permissions.
/// </summary>
public class AuthUser
{
    /// <summary>
    /// The unique identifier of this sign-in account.
    /// </summary>
    public AuthUserId Id { get; init; } = null!;
    /// <summary>
    /// The email address associated with the user.
    /// </summary>
    public Email Email { get; private set; } = null!;
    /// <summary>
    /// The stored hash of the account password.
    /// </summary>
    public string PasswordHash { get; private set; } = string.Empty;
    /// <summary>
    /// The refresh token currently associated with the account.
    /// </summary>
    public string? RefreshToken { get; private set; }
    /// <summary>
    /// The time when the current refresh token expires.
    /// </summary>
    public DateTime? RefreshTokenExpiryTime { get; private set; }

    /// <summary>
    /// The current state of the sign-in account.
    /// </summary>
    public AuthUserStatus Status { get; private set; }

    /// <summary>
    /// The permissions assigned to the sign-in account.
    /// </summary>
    public IReadOnlyList<AccessPermission> Permissions => _permissions.AsReadOnly();

    private readonly List<AccessPermission> _permissions = [];

    /// <summary>
    /// The concurrency version used to detect changes since the record was loaded.
    /// </summary>
    public byte[] RowVersion { get; private set; } = [];


    /// <summary>
    /// Creates a sign-in account from the supplied values.
    /// </summary>
    /// <param name="emailAddress">
    /// The email address used by the operation.
    /// </param>
    /// <param name="passwordHash">
    /// The stored hash of the account password.
    /// </param>
    /// <param name="permissions">
    /// The permissions supplied for this operation.
    /// </param>
    /// <returns>
    /// The resulting auth user.
    /// </returns>
    /// <exception cref="DomainException">
    /// The email address or password hash is missing.
    /// </exception>
    public static AuthUser Create(
        string emailAddress,
        string passwordHash,
        List<AccessPermission> permissions
        )
    {
        return Create(emailAddress, passwordHash, permissions, new AuthUserId(Guid.NewGuid()));
    }

    /// <summary>
    /// Creates a pending authentication user with a supplied identifier.
    /// </summary>
    /// <param name="emailAddress">
    /// The email address used to sign in.
    /// </param>
    /// <param name="passwordHash">
    /// The hashed sign-in password.
    /// </param>
    /// <param name="permissions">
    /// The user's permissions.
    /// </param>
    /// <param name="id">
    /// The identifier shared with the user profile.
    /// </param>
    /// <returns>
    /// The new authentication user.
    /// </returns>
    public static AuthUser Create(
        string emailAddress,
        string passwordHash,
        List<AccessPermission> permissions,
        AuthUserId id)
    {
        if (string.IsNullOrWhiteSpace(emailAddress))
            throw new DomainException("Email could not be set, no value");

        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new DomainException("Password hash could not be set, no value");

        var email = new Email(emailAddress);

        var user = new AuthUser(email, passwordHash, permissions) { Id = id };

        return user;
    }

    /// <summary>
    /// Grants the specified permission to the account.
    /// </summary>
    /// <param name="permission">
    /// The permission used by the operation.
    /// </param>
    /// <exception cref="DomainException">
    /// The account already has the permission.
    /// </exception>
    public void AddPermission(AccessPermission permission)
    {
        if (_permissions.Contains(permission) == true)
            throw new DomainException("User already has this permission");

        _permissions.Add(permission);
    }

    /// <summary>
    /// Revokes the specified permission from the account.
    /// </summary>
    /// <param name="permission">
    /// The permission used by the operation.
    /// </param>
    /// <exception cref="DomainException">
    /// The account does not have the permission.
    /// </exception>
    public void RemovePermission(AccessPermission permission)
    {
        if (_permissions.Contains(permission) == false)
            throw new DomainException("User does not have this permission");

        _permissions.Remove(permission);
    }



    /// <summary>
    /// Sets the account refresh token and updates its expiry when requested.
    /// </summary>
    /// <param name="refreshToken">
    /// The refresh token used by the operation.
    /// </param>
    /// <param name="refreshExpiryTime">
    /// Whether refresh expiry time.
    /// </param>
    /// <exception cref="DomainException">
    /// The refresh token is empty.
    /// </exception>
    public void SetRefreshToken(string refreshToken, bool refreshExpiryTime)
    {
        if (string.IsNullOrWhiteSpace(refreshToken))
            throw new DomainException("Refresh token could not be set, no value");

        if (refreshExpiryTime == true)
            RefreshTokenExpiryTime = DateTime.UtcNow.AddHours(8);

        RefreshToken = refreshToken;
    }

    /// <summary>
    /// Changes the email stored on the sign-in account.
    /// </summary>
    /// <param name="newEmail">
    /// The new email used by the operation.
    /// </param>
    /// <exception cref="DomainException">
    /// The new email equals the current email, or the email is invalid.
    /// </exception>
    public void ChangeEmail(string newEmail)
    {
        var email = new Email(newEmail);

        if (Email == email)
            throw new DomainException("New and old email can not be the same");

        Email = email;
    }

    /// <summary>
    /// Changes the password stored on the sign-in account.
    /// </summary>
    /// <param name="passwordHash">
    /// The stored hash of the account password.
    /// </param>
    /// <exception cref="DomainException">
    /// The new password hash is empty.
    /// </exception>
    public void ChangePassword(string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new DomainException("Passwordhash could not be set, no value");

        PasswordHash = passwordHash;
    }

    /// <summary>
    /// Marks the account as active.
    /// </summary>
    /// <exception cref="DomainException">
    /// The account is already active.
    /// </exception>
    public void SetStatusActive()
    {
        if (Status == AuthUserStatus.Active)
            throw new DomainException("User is already active");

        Status = AuthUserStatus.Active;
    }

    /// <summary>
    /// Marks the account as pending activation.
    /// </summary>
    /// <exception cref="DomainException">
    /// The account is already pending.
    /// </exception>
    public void SetStatusPending()
    {
        if (Status == AuthUserStatus.Pending)
            throw new DomainException("User status is already pending");

        Status = AuthUserStatus.Pending;
    }

    private AuthUser(Email email, string passwordHash, List<AccessPermission> permissions)
    {
        Email = email;
        PasswordHash = passwordHash;
        Status = AuthUserStatus.Pending;
        _permissions = permissions;
    }

    // EF core constructor
    private AuthUser() { }
}
