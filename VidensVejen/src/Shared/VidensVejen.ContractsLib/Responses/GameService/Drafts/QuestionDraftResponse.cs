namespace VidensVejen.ContractsLib.Responses.GameService.Drafts;

/// <summary>
/// 
/// </summary>
/// <param name="Id"></param>
/// <param name="Text"></param>
/// <param name="TextEn"></param>
/// <param name="Choices"></param>
public record QuestionDraftResponse(
    Guid Id,
    string? Text,
    string? TextEn,
    List<ChoiceDraftResponse> Choices
    )
{
    /// <summary>
    /// A unique identifier for the question.
    /// </summary>
    public Guid Id { get; init; } = Id;

    /// <summary>
    /// The text of the question in Danish.
    /// </summary>
    public string? Text { get; init; } = Text;

    /// <summary>
    /// The text of the question in English.
    /// </summary>
    public string? TextEn { get; init; } = TextEn;

    /// <summary>
    /// The choices saved in the draft.
    /// </summary>
    public List<ChoiceDraftResponse> Choices { get; init; } = Choices;
}
