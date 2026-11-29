namespace VidensVejen.ContractsLib.Requests.GameService.Quizzes;

/// <summary>
/// Supplies the expected version when deleting a published quiz.
/// </summary>
/// <param name="RowVersion">
/// The version of the published quiz returned by the API, used for optimistic concurrency. JSON uses Base64.
/// </param>
/// <example>
/// {
///     "rowVersion": "AAAAAAAAB9E="
/// }
/// </example>
public record DeleteQuizRequest(byte[] RowVersion)
{
    /// <summary>
    /// The version of the quiz returned by the API, used for optimistic concurrency. JSON uses Base64.
    /// </summary>
    public byte[] RowVersion { get; init; } = RowVersion;
}
