using ExhibitionService.DomainLib.Entities.Exhibitions;
using ExhibitionService.DomainLib.ValueObjects.Exhibitions;
using ExhibitionService.DomainLib.ValueObjects.ServiceIds;

namespace ExhibitionService.DomainLib.Tests.Exhibitions;

public class SubjectTests
{
    [Fact]
    public void Create_GivenQuizSubjectWithoutTopics_PreservesReference()
    {
        //Arrange
        var quizId = Guid.NewGuid();

        //Act
        var exhibition = Exhibition.Create(new ExhibitionId(Guid.NewGuid()), "Name", "Name EN", new ExhibitionTheme(new ImageId(Guid.NewGuid()),
             new ImageId(Guid.NewGuid()), "system"), [new NewSubject("Quiz", "Quiz EN", "quiz", "Description",
            "Description EN", quizId, new SubjectTheme("#123456", "#FFFFFF"), [])]);

        //Assert
        var subject = Assert.Single(exhibition.Subjects);
        Assert.Equal(quizId, subject.QuizId?.Value);
        Assert.Empty(subject.Topics);
        Assert.Equal(0, subject.Position);
    }

    [Fact]
    public void Create_GivenMultipleSubjects_AssignsPositionsInInputOrder()
    {
        //Arrange
        var quizId = Guid.NewGuid();
        List<NewSubject> subjects =
        [
            new NewSubject("First", "First EN", "first", "Description", "Description EN", quizId, new SubjectTheme("#123456", "#FFFFFF"), []),
            new NewSubject("Second", "Second EN", "second", "Description", "Description EN", quizId, new SubjectTheme("#123456", "#FFFFFF"), [])
        ];

        //Act
        var exhibition = Exhibition.Create(new ExhibitionId(Guid.NewGuid()), "Name", "Name EN", new ExhibitionTheme(new ImageId(Guid.NewGuid()),
             new ImageId(Guid.NewGuid()), "system"), subjects);

        //Assert
        Assert.Equal("First", exhibition.Subjects[0].Title);
        Assert.Equal(0, exhibition.Subjects[0].Position);
        Assert.Equal("Second", exhibition.Subjects[1].Title);
        Assert.Equal(1, exhibition.Subjects[1].Position);
        Assert.NotEqual(exhibition.Subjects[0].Id, exhibition.Subjects[1].Id);
    }
}
