namespace EmailService.ApplicationLib.Dtos;

/// <summary>
/// Represents the information required to send an email.
/// </summary>
/// <param name="Name">The recipient's name.</param>
/// <param name="Email">The recipient's email address.</param>
/// <param name="Subject">The email subject.</param>
/// <param name="Body">The email body.</param>
public record SendEmailDto(
    string Name,
    string Email,
    string Subject,
    string Body
    );
