using System.Reflection;

namespace VidensVejen.ContractsLib;

/// <summary>
/// Provides a reference to the assembly containing the VidensVejen contracts library.
/// </summary>
public static class AssemblyReference
{
    /// <summary>
    /// Gets the assembly containing the <see cref="AssemblyReference"/> type.
    /// </summary>
    public static readonly Assembly Assembly = typeof(AssemblyReference).Assembly;
}
