namespace VidensVejen.ContractsLib.Requests.GameService.Drafts;

/// <summary>
/// Supplies the expected version when deleting a quiz draft.
/// </summary>
/// <param name="RowVersion">
/// The version of the quiz draft returned by the API, used for optimistic concurrency. JSON uses Base64.
/// </param>
/// <example>
/// {
///     "rowVersion": "AAAAAAAAB9E="
/// }
/// </example>
public record DeleteQuizDraftRequest(byte[] RowVersion)
{
    /// <summary>
    /// The version of the quiz draft returned by the API, used for optimistic concurrency. JSON uses Base64.
    /// </summary>
    public byte[] RowVersion { get; init; } = RowVersion;
}
