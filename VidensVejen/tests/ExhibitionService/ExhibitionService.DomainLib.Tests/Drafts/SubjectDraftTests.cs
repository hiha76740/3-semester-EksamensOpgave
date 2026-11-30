using ExhibitionService.DomainLib.Entities.Drafts;
using ExhibitionService.DomainLib.ValueObjects.Drafts;

namespace ExhibitionService.DomainLib.Tests.Drafts;

public class SubjectDraftTests
{
    [Fact]
    public void Update_GivenQuizReferences_PreservesBothReferencesAndQuizFlag()
    {
        // Arrange
        var draft = ExhibitionDraft.Create();
        var quizId = Guid.NewGuid();
        var quizDraftId = Guid.NewGuid();

        // Act
        draft.UpdateExhibitionDraft(null, null, new ExhibitionDraftTheme(null, null, "system"), [new NewSubjectDraft("Quiz",
             "Quiz EN", "quiz", null, null, quizId, quizDraftId, true, new SubjectDraftTheme("#123456",
             "#FFFFFF"), [])]);

        // Assert
        var subject = Assert.Single(draft.SubjectDrafts);
        Assert.NotEqual(Guid.Empty, subject.Id.Value);
        Assert.Equal(quizId, subject.QuizId?.Value);
        Assert.Equal(quizDraftId, subject.QuizDraftId?.Value);
        Assert.True(subject.IsQuiz);
        Assert.Equal("Quiz", subject.Title);
        Assert.Equal("Quiz EN", subject.TitleEn);
        Assert.Equal("quiz", subject.Slug);
    }

    [Fact]
    public void Update_GivenEmptySubject_AcceptsIncompleteDraft()
    {
        // Arrange
        var draft = ExhibitionDraft.Create();

        // Act
        draft.UpdateExhibitionDraft(null, null, new ExhibitionDraftTheme(null, null, "system"), [new NewSubjectDraft(null,
             null, null, null, null, null, null, false, new SubjectDraftTheme("#123456", "#FFFFFF"), [])]);

        // Assert
        var subject = Assert.Single(draft.SubjectDrafts);
        Assert.Null(subject.Title);
        Assert.Null(subject.QuizId);
        Assert.Null(subject.QuizDraftId);
        Assert.Empty(subject.TopicDrafts);
    }
}
