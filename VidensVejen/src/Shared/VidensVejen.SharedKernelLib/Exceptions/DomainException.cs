namespace VidensVejen.SharedKernelLib.Exceptions;

/// <summary>
/// Indicates that a domain rule prevented an operation.
/// </summary>
public class DomainException(string message) : Exception(message)
{
}
