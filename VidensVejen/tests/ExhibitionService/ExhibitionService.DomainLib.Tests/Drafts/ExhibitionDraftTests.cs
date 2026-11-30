using ExhibitionService.DomainLib.Entities.Drafts;
using ExhibitionService.DomainLib.ValueObjects.Drafts;
using ExhibitionService.DomainLib.ValueObjects.Exhibitions;
using ExhibitionService.DomainLib.ValueObjects.ServiceIds;

namespace ExhibitionService.DomainLib.Tests.Drafts;

public class ExhibitionDraftTests
{
    [Fact]
    public void Create_CreatesEmptyDraftWithUniqueId()
    {
        // Act
        var draft = ExhibitionDraft.Create();
        var second = ExhibitionDraft.Create();

        // Assert
        Assert.NotEqual(Guid.Empty, draft.Id.Value);
        Assert.NotEqual(draft.Id, second.Id);
        Assert.Null(draft.Name);
        Assert.Null(draft.Theme.MascotImage);
        Assert.Null(draft.Theme.FrameImage);
        Assert.Equal("system", draft.Theme.FontKey);
        Assert.Null(draft.SourceExhibitionId);
        Assert.Empty(draft.SubjectDrafts);
    }

    [Fact]
    public void Update_GivenEmptyFields_ClearsContentAndPreservesRevisionLink()
    {
        // Arrange
        var sourceId = new ExhibitionId(Guid.NewGuid());
        var draft = ExhibitionDraft.CreateRevision(sourceId, []);
        var id = draft.Id;
        draft.UpdateExhibitionDraft("Name", "Name EN", new ExhibitionDraftTheme(new ImageId(Guid.NewGuid()),
             null, "system"), [new NewSubjectDraft(null, null, null, null, null, null, null, false, new SubjectDraftTheme("#123456",
             "#FFFFFF"), [])]);

        // Act
        draft.UpdateExhibitionDraft(null, null, new ExhibitionDraftTheme(null, null, "system"), null);

        // Assert
        Assert.Equal(id, draft.Id);
        Assert.Equal(sourceId, draft.SourceExhibitionId);
        Assert.Null(draft.Name);
        Assert.Null(draft.NameEn);
        Assert.Null(draft.Theme.MascotImage);
        Assert.Null(draft.Theme.FrameImage);
        Assert.Equal("system", draft.Theme.FontKey);
        Assert.Empty(draft.SubjectDrafts);
    }

    [Fact]
    public void Update_GivenNewSubjects_ReplacesOldSubjectsAndRestartsPositions()
    {
        // Arrange
        var draft = ExhibitionDraft.Create();
        draft.UpdateExhibitionDraft("Old", null, new ExhibitionDraftTheme(null, null, "system"), [new NewSubjectDraft("Old subject",
             null, null, null, null, null, null, false, new SubjectDraftTheme("#123456", "#FFFFFF"), [])]);

        // Act
        draft.UpdateExhibitionDraft("New", "New EN", new ExhibitionDraftTheme(null, null, "system"), [new NewSubjectDraft("First",
             null, null, null, null, null, null, false, new SubjectDraftTheme("#123456", "#FFFFFF"), []),
             new NewSubjectDraft("Second", null, null, null, null, null, null, false, new SubjectDraftTheme("#123456", "#FFFFFF"), [])]);

        // Assert
        Assert.Equal("New", draft.Name);
        Assert.Equal("New EN", draft.NameEn);
        Assert.Equal(2, draft.SubjectDrafts.Count);
        Assert.Equal("First", draft.SubjectDrafts[0].Title);
        Assert.Equal(0, draft.SubjectDrafts[0].Position);
        Assert.Equal("Second", draft.SubjectDrafts[1].Title);
        Assert.Equal(1, draft.SubjectDrafts[1].Position);
    }
}
