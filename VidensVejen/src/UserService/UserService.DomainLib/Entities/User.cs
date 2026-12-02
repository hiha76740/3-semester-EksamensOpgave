using UserService.DomainLib.ValueObjects;
using VidensVejen.SharedKernelLib.Exceptions;

namespace UserService.DomainLib.Entities;

/// <summary>
/// Represents the user profile stored by UserService.
/// </summary>
public class User
{
    /// <summary>
    /// The unique identifier of this user.
    /// </summary>
    public UserId Id { get; init; } = null!;
    /// <summary>
    /// The first name associated with this user.
    /// </summary>
    public string Firstname { get; private set; } = string.Empty;

    /// <summary>
    /// The surname associated with this user.
    /// </summary>
    public string Surname { get; private set; } = string.Empty;

    /// <summary>
    /// The email address associated with the user.
    /// </summary>
    public Email EmailAddress { get; private set; } = null!;

    /// <summary>
    /// The concurrency version used to detect changes since the record was loaded.
    /// </summary>
    public byte[] RowVersion { get; private set; } = [];



    /// <summary>
    /// Creates a user from the supplied values.
    /// </summary>
    /// <param name="id">
    /// The identifier used to select the record for create.
    /// </param>
    /// <param name="firstname">
    /// The user's first name.
    /// </param>
    /// <param name="surname">
    /// The user's surname.
    /// </param>
    /// <param name="emailAddress">
    /// The email address used by the operation.
    /// </param>
    /// <returns>
    /// The resulting user.
    /// </returns>
    /// <exception cref="DomainException">
    /// The user identifier, name or email is missing or invalid.
    /// </exception>
    public static User Create(UserId id, string firstname, string surname, string emailAddress)
    {
        if (id == null || id.Value == Guid.Empty)
            throw new DomainException("Id could not be set, no value");

        if (string.IsNullOrWhiteSpace(firstname))
            throw new DomainException("Firstname could not be set, no value");

        if (string.IsNullOrWhiteSpace(surname))
            throw new DomainException("Surname could not be set, no value");

        if (string.IsNullOrWhiteSpace(emailAddress))
            throw new DomainException("Email could not be set, no value");

        var email = new Email(emailAddress);

        var user = new User(id, firstname, surname, email);

        return user;
    }

    /// <summary>
    /// Changes the first name stored on the user.
    /// </summary>
    /// <param name="newFirstname">
    /// The new firstname used by the operation.
    /// </param>
    /// <exception cref="DomainException">
    /// The new first name is empty.
    /// </exception>
    public void ChangeFirstname(string newFirstname)
    {
        if (string.IsNullOrWhiteSpace(newFirstname))
            throw new DomainException("Firstname could not be set, no value");

        Firstname = newFirstname;
    }

    /// <summary>
    /// Changes the surname stored on the user.
    /// </summary>
    /// <param name="newSurname">
    /// The new surname used by the operation.
    /// </param>
    /// <exception cref="DomainException">
    /// The new surname is empty.
    /// </exception>
    public void ChangeSurname(string newSurname)
    {
        if (string.IsNullOrWhiteSpace(newSurname))
            throw new DomainException("Firstname could not be set, no value");

        Surname = newSurname;
    }

    /// <summary>
    /// Changes the email stored on the user.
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

        if (EmailAddress == email)
            throw new DomainException("New and old email can not be the same");

        EmailAddress = email;
    }

    private User(UserId id, string firstname, string surname, Email email)
    {
        Id = id;
        Firstname = firstname;
        Surname = surname;
        EmailAddress = email;
    }

    // EF constructor
    private User() { }
}
