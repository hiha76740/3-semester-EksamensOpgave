namespace VidensVejen.SharedKernelLib.Exceptions;

/// <summary>
/// Indicates that the sign-in account has not been activated.
/// </summary>
/// <param name="message">
/// The message used by the operation.
/// </param>
public class UserNotActivatedException(string message) : Exception(message)
{
}
