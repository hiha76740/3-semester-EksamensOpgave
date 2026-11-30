using ExhibitionService.DomainLib.Entities.Drafts;
using ExhibitionService.DomainLib.ValueObjects.Drafts;

namespace ExhibitionService.DomainLib.Tests.Drafts;

public class TopicDraftTests
{
    [Fact]
    public void Create_GivenMultipleTopics_PreservesValuesAndAssignsPositions()
    {
        // Arrange
        var draft = ExhibitionDraft.Create();

        // Act
        draft.UpdateExhibitionDraft(null, null, new ExhibitionDraftTheme(null, null, "system"), [new NewSubjectDraft(null,
             null, null, null, null, null, null, false, new SubjectDraftTheme("#123456", "#FFFFFF"), [new NewTopicDraft("First",
             "First EN", null, null, null, null, null, null, null, null, "Quote", "Quote EN", new TopicDraftTheme("#123456",
             "#FFFFFF")),
                 new NewTopicDraft(null, null, null, null, null, null, null, null, null, null, null, null, new TopicDraftTheme("#123456", "#FFFFFF"))])]);
        var topics = Assert.Single(draft.SubjectDrafts).TopicDrafts;

        // Assert
        Assert.Equal(2, topics.Count);
        Assert.Equal("First", topics[0].Title);
        Assert.Equal("First EN", topics[0].TitleEn);
        Assert.Equal("Quote", topics[0].Quote);
        Assert.Equal("Quote EN", topics[0].QuoteEn);
        Assert.Equal(0, topics[0].Position);
        Assert.Equal(1, topics[1].Position);
        Assert.Null(topics[1].Title);
    }
}
