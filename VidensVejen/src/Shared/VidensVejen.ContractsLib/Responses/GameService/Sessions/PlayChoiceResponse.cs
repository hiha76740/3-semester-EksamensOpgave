namespace VidensVejen.ContractsLib.Responses.GameService.Sessions;

/// <summary>
/// Returns the choice text and selection index used during play.
/// </summary>
/// <param name="Index">
/// The zero-based index to submit when selecting this choice.
/// </param>
/// <param name="Text">
/// The answer choice text in Danish.
/// </param>
/// <param name="TextEn">
/// The answer choice text in English. This can be null.
/// </param>
/// <example>
/// {
///     "index": 0,
///     "text": "Pap",
///     "textEn": "Cardboard"
/// }
/// </example>
public record PlayChoiceResponse(
    int Index,
    string Text,
    string? TextEn
    )
{
    /// <summary>
    /// The zero-based index to submit when selecting this choice.
    /// </summary>
    public int Index { get; init; } = Index;

    /// <summary>
    /// The answer choice text in Danish.
    /// </summary>
    public string Text { get; init; } = Text;

    /// <summary>
    /// The answer choice text in English. This can be null.
    /// </summary>
    public string? TextEn { get; init; } = TextEn;
}
