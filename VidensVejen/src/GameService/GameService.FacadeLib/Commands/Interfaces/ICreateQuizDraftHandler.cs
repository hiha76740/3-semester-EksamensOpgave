namespace GameService.FacadeLib.Commands.Interfaces;

/// <summary>
/// Creates an empty quiz draft and returns its identifier.
/// </summary>
public interface ICreateQuizDraftHandler
{
    /// <summary>
    /// Creates an empty quiz draft and returns its identifier.
    /// </summary>
    /// <returns>
    /// The identifier returned by the operation.
    /// </returns>
    Task<Guid> HandleAsync();
}
