namespace VidensVejen.SharedKernelLib.Exceptions;

/// <summary>
/// Indicates that the stored version changed after it was read.
/// </summary>
/// <param name="message">
/// The message used by the operation.
/// </param>
/// <param name="innerException">
/// The inner exception used by the operation.
/// </param>
public class ConcurrencyConflictException(string message, Exception? innerException = null) : Exception(message, innerException)
{
}
