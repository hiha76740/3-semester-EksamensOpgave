namespace VidensVejen.ContractsLib.Requests.GameService.Quizzes;

/// <summary>
/// 
/// </summary>
/// <param name="Text"></param>
/// <param name="TextEn"></param>
/// <param name="Choices"></param>
public record PublishQuestionRequest(
    string Text,
    string TextEn,
    List<PublishChoiceRequest> Choices
    )
{
    /// <summary>
    /// The text of the question in Danish.
    /// </summary>
    public string Text { get; init; } = Text;

    /// <summary>
    /// The text of the question in English.
    /// </summary>
    public string TextEn { get; init; } = TextEn;

    /// <summary>
    /// A list of the choices you want the question to have.
    /// </summary>
    public List<PublishChoiceRequest> Choices { get; init; } = Choices;
}
