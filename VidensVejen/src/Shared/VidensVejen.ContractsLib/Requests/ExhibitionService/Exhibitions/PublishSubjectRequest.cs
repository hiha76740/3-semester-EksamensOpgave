namespace VidensVejen.ContractsLib.Requests.ExhibitionService.Exhibitions;

/// <summary>
/// 
/// </summary>
/// <param name="Title"></param>
/// <param name="TitleEn"></param>
/// <param name="Slug"></param>
/// <param name="Description"></param>
/// <param name="DescriptionEn"></param>
/// <param name="QuizId"></param>
/// <param name="Topics"></param>
public record PublishSubjectRequest(
    string Title,
    string TitleEn,
    string Slug,
    string Description,
    string DescriptionEn,
    Guid? QuizId,
    List<PublishTopicRequest> Topics
    )
{
    /// <summary>
    /// The title of the subject.
    /// </summary>
    public string Title { get; init; } = Title;

    /// <summary>
    /// The english title of the subject.
    /// </summary>
    public string TitleEn { get; init; } = TitleEn;

    /// <summary>
    /// The slug of the subject.
    /// </summary>
    public string Slug { get; init; } = Slug;

    /// <summary>
    /// The description of the subject.
    /// </summary>
    public string Description { get; init; } = Description;

    /// <summary>
    /// The description of the subject.
    /// </summary>
    public string DescriptionEn { get; init; } = DescriptionEn;

    /// <summary>
    /// Gets the identifier of the published quiz.
    /// </summary>
    public Guid? QuizId { get; init; } = QuizId;

    /// <summary>
    /// The list of topics you want under the subject.
    /// </summary>
    public List<PublishTopicRequest> Topics { get; init; } = Topics;
}
