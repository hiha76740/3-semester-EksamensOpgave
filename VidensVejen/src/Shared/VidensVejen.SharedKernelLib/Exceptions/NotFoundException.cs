namespace VidensVejen.SharedKernelLib.Exceptions;

/// <summary>
/// Indicates that the requested entity could not be found.
/// </summary>
public class NotFoundException(string message) : Exception(message)
{
}
