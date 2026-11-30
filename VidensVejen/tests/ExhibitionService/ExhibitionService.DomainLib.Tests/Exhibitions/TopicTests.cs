using ExhibitionService.DomainLib.Entities.Exhibitions;
using ExhibitionService.DomainLib.ValueObjects.Exhibitions;
using ExhibitionService.DomainLib.ValueObjects.ServiceIds;

namespace ExhibitionService.DomainLib.Tests.Exhibitions;

public class TopicTests
{
    [Fact]
    public void Create_GivenMultipleTopics_PreservesValuesAndAssignsPositions()
    {
        // Arrange
        List<NewTopic> input =
        [
            new NewTopic("First", "First EN", "Description", "Description EN", "Body", "Body EN", "Label",
                 "Label EN", "Text", "Text EN", "Quote", "Quote EN", new TopicTheme("#123456", "#FFFFFF")),
            new NewTopic("Second", "Second EN", "Description", "Description EN", "Body", "Body EN", "Label",
                 "Label EN", "Text", "Text EN", null, null, new TopicTheme("#123456", "#FFFFFF"))
        ];

        // Act
        var exhibition = Exhibition.Create(new ExhibitionId(Guid.NewGuid()), "Name", "Name EN", new ExhibitionTheme(new ImageId(Guid.NewGuid()),
             new ImageId(Guid.NewGuid()), "system"), [new NewSubject("Subject", "Subject EN", "subject",
             "Description", "Description EN", null, new SubjectTheme("#123456", "#FFFFFF"), input)]);
        var topics = Assert.Single(exhibition.Subjects).Topics;

        // Assert
        Assert.Equal(2, topics.Count);
        Assert.Equal("First", topics[0].Title);
        Assert.Equal("First EN", topics[0].TitleEn);
        Assert.Equal("Quote", topics[0].Quote);
        Assert.Equal("Quote EN", topics[0].QuoteEn);
        Assert.Equal(0, topics[0].Position);
        Assert.Equal(1, topics[1].Position);
        Assert.Equal("Second", topics[1].Title);
        Assert.Null(topics[1].Quote);
    }
}
