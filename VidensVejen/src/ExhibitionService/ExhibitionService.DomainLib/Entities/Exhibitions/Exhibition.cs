using ExhibitionService.DomainLib.ValueObjects.Exhibitions;
using ExhibitionService.DomainLib.ValueObjects.ServiceIds;
using VidensVejen.SharedKernelLib.Exceptions;

namespace ExhibitionService.DomainLib.Entities.Exhibitions;

/// <summary>
/// 
/// </summary>
public class Exhibition
{
    /// <summary>
    /// 
    /// </summary>
    public ExhibitionId Id { get; init; } = null!;

    /// <summary>
    /// 
    /// </summary>
    public string Name { get; private set; } = string.Empty;

    /// <summary>
    /// 
    /// </summary>
    public string NameEn { get; private set; } = string.Empty;

    /// <summary>
    /// 
    /// </summary>
    public IReadOnlyList<Subject> Subjects => _subjects.AsReadOnly();

    private readonly List<Subject> _subjects = [];

    /// <summary>
    /// 
    /// </summary>
    public byte[] RowVersion { get; private set; } = [];

    /// <summary>
    /// Gets the timestamp updated when aggregate content changes.
    /// </summary>
    public DateTime LastModifiedAtUtc { get; private set; }

    /// <summary>
    /// 
    /// </summary>
    public ExhibitionTheme Theme { get; set; } = null!;

    /// <summary>
    /// 
    /// </summary>
    /// <param name="id"></param>
    /// <param name="exhibitionName"></param>
    /// <param name="exhibitionNameEn"></param>
    /// <param name="theme"></param>
    /// <param name="subjects"></param>
    /// <returns></returns>
    /// <exception cref="DomainException"></exception>
    public static Exhibition Create(
        ExhibitionId id,
        string exhibitionName,
        string exhibitionNameEn,
        ExhibitionTheme theme,
        List<NewSubject> subjects)
    {
        if (id == null)
            throw new DomainException("Could not set Id, no value");

        if (string.IsNullOrWhiteSpace(exhibitionName))
            throw new DomainException("Exhibition must have a name.");

        if (string.IsNullOrWhiteSpace(exhibitionNameEn))
            throw new DomainException("Exhibition must have a english name.");

        if (subjects.Count == 0)
            throw new DomainException("An exhibition must have at least one subject");

        if (theme == null)
            throw new DomainException("Exhibition must have a theme");

        var exhibition = new Exhibition(id, exhibitionName, exhibitionNameEn, theme, subjects);

        return exhibition;
    }


    /// <summary>
    /// Applies validated publication content to this exhibition.
    /// </summary>
    public void ApplyRevision(Exhibition revision)
    {
        if (revision.Id != Id)
        {
            throw new DomainException("The revision belongs to a different exhibition.");
        }

        LastModifiedAtUtc = DateTime.UtcNow;
        Name = revision.Name;
        NameEn = revision.NameEn;
        Theme = revision.Theme;
        _subjects.Clear();
        _subjects.AddRange(revision.Subjects);
    }

    private void AddSubject(NewSubject newSubject)
    {
        QuizId? quizId = null;

        if (newSubject.QuizId.HasValue)
        {
            quizId = new QuizId(newSubject.QuizId.Value);
        }

        var subject = new Subject(
            newSubject.Title,
            newSubject.TitleEn,
            newSubject.Slug,
            newSubject.Description,
            newSubject.DescriptionEn,
            quizId,
            _subjects.Count,
            newSubject.Theme,
            newSubject.Topics
            );

        _subjects.Add(subject);
    }


    private Exhibition(ExhibitionId id, string exhibitionName, string exhibitionNameEn, ExhibitionTheme theme, List<NewSubject> subjects)
    {
        Id = id;
        Name = exhibitionName;
        NameEn = exhibitionNameEn;
        Theme = theme;

        foreach (var subject in subjects)
        {
            AddSubject(subject);
        }
    }

    // EF constructor
    private Exhibition() { }
}
