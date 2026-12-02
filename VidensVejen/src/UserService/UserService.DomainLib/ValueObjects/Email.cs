using System.Globalization;
using VidensVejen.SharedKernelLib.Exceptions;

namespace UserService.DomainLib.ValueObjects;

/// <summary>
/// Represents a validated and normalized email address.
/// </summary>
public record Email
{
    /// <summary>
    /// The underlying value of the email.
    /// </summary>
    public string Value { get; init; }
    /// <summary>
    /// Initializes a email from the supplied values.
    /// </summary>
    /// <param name="value">
    /// The underlying value of the email.
    /// </param>
    /// <exception cref="DomainException">
    /// The email address is empty or invalid.
    /// </exception>
    public Email(string value)
    {
        if (value.Contains('@') == false)
            throw new DomainException("Email is not valid");

        if (string.IsNullOrWhiteSpace(value))
            throw new DomainException("Email address can not be empty");

        Value = value.ToLower(CultureInfo.CurrentCulture);
    }
}

