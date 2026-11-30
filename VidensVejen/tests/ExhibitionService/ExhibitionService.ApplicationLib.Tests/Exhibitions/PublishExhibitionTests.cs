using ExhibitionService.ApplicationLib.Handlers;
using ExhibitionService.ApplicationLib.Repositories;
using ExhibitionService.ApplicationLib.Services;
using ExhibitionService.DomainLib.Entities.Exhibitions;
using ExhibitionService.DomainLib.ValueObjects.ServiceIds;
using ExhibitionService.FacadeLib.Commands.DTOs.Exhibitions;
using ExhibitionService.FacadeLib.Commands.Interfaces;
using Microsoft.Extensions.Logging;
using Moq;
using VidensVejen.BuildingBlocksLib.UnitOfWork;
using VidensVejen.SharedKernelLib.Exceptions;

namespace ExhibitionService.ApplicationLib.Tests.Exhibitions;

public class PublishExhibitionTests
{

    private static PublishExhibitionCommand CreateCommand()
    {
        return new PublishExhibitionCommand(Guid.NewGuid(), "Ocean", "Ocean EN", Guid.NewGuid(), Guid.NewGuid(),
             "system", [new PublishSubjectCommand("Coast", "Coast EN", "coast", "Description", "Description EN",
             null, "#123456", "#FFFFFF", [new PublishTopicCommand("Seaweed", "Seaweed EN", "Description",
             "Description EN", "Body", "Body EN", "Label", "Label EN", "Text", "Text EN", "Quote", "Quote EN",
             "#123456", "#FFFFFF")])], []);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Handle_GivenImageLookup_OnlyCreatesWhenImageExists(bool exists)
    {
        // Arrange
        var command = CreateCommand();
        var repository = new Mock<IExhibitionRepository>();
        var images = new Mock<IImageService>();
        var logger = new Mock<ILogger<PublishExhibitionHandler>>();
        images.Setup(s => s.ExistsAsync(new ImageId(command.FrameImageId))).ReturnsAsync(true);
        images.Setup(s => s.ExistsAsync(new ImageId(command.MascotImageId))).ReturnsAsync(exists);
        Exhibition? captured = null;
        repository.Setup(r => r.AddAsync(It.IsAny<Exhibition>())).Callback<Exhibition>(e => captured = e);
        IPublishExhibitionHandler handler = new PublishExhibitionHandler(repository.Object, new Mock<IExhibitionDraftRepository>().Object,
             images.Object, logger.Object, new Mock<IUnitOfWork>().Object);

        // Act & Assert
        if (exists == false)
        {
            await Assert.ThrowsAsync<InvalidOperationException>(() => handler.HandleAsync(command));
            repository.VerifyNoOtherCalls();
            return;
        }

        await handler.HandleAsync(command);
        Assert.NotNull(captured);
        Assert.Equal(command.Id, captured.Id.Value);
        Assert.Equal(command.ExhibtionName, captured.Name);
        Assert.Equal(command.ExhibitionNameEn, captured.NameEn);
        Assert.Equal(command.MascotImageId, captured.Theme.MascotImage.Value);
        Assert.Equal(command.FrameImageId, captured.Theme.FrameImage.Value);
        Assert.Equal(command.FontKey, captured.Theme.FontKey);
        var subject = Assert.Single(captured.Subjects);
        Assert.Equal("Coast", subject.Title);
        Assert.Equal("Coast EN", subject.TitleEn);
        Assert.Equal("Description EN", subject.DescriptionEn);
        Assert.Equal("coast", subject.Slug);
        Assert.Equal("Description", subject.Description);
        var topic = Assert.Single(subject.Topics);
        Assert.Equal("Seaweed", topic.Title);
        Assert.Equal("Description", topic.Description);
        Assert.Equal("Body", topic.Body);
        Assert.Equal("Label", topic.CalloutLabel);
        Assert.Equal("Text", topic.CalloutText);
        Assert.Equal("Quote", topic.Quote);
        Assert.Equal("Seaweed EN", topic.TitleEn);
        Assert.Equal("Description EN", topic.DescriptionEn);
        Assert.Equal("Body EN", topic.BodyEn);
        Assert.Equal("Label EN", topic.CalloutLabelEn);
        Assert.Equal("Text EN", topic.CalloutTextEn);
        Assert.Equal("Quote EN", topic.QuoteEn);
        Assert.Equal("#123456", subject.Theme.ButtonColor);
        Assert.Equal("#FFFFFF", subject.Theme.TextColor);
        Assert.Equal("#123456", topic.Theme.ButtonColor);
        Assert.Equal("#FFFFFF", topic.Theme.TextColor);
        repository.Verify(r => r.AddAsync(captured), Times.Once);
        repository.Verify(r => r.SaveAsync(), Times.Once);
    }

    [Fact]
    public async Task Handle_GivenSaveFailure_Rethrows()
    {
        // Arrange
        var command = CreateCommand();
        var repository = new Mock<IExhibitionRepository>();
        var images = new Mock<IImageService>();
        images.Setup(s => s.ExistsAsync(It.IsAny<ImageId>())).ReturnsAsync(true);
        var expected = new InvalidOperationException("Save failed");
        repository.Setup(r => r.SaveAsync()).ThrowsAsync(expected);
        IPublishExhibitionHandler handler = new PublishExhibitionHandler(
            repository.Object, new Mock<IExhibitionDraftRepository>().Object, images.Object, new Mock<ILogger<PublishExhibitionHandler>>().Object,
                 new Mock<IUnitOfWork>().Object);

        // Act & Assert
        var actual = await Assert.ThrowsAsync<InvalidOperationException>(() => handler.HandleAsync(command));
        Assert.Same(expected, actual);
        repository.Verify(r => r.AddAsync(It.IsAny<Exhibition>()), Times.Once);
    }

    [Fact]
    public async Task Handle_GivenInvalidEnglishName_ThrowsWithoutWriting()
    {
        // Arrange
        var command = CreateCommand() with { ExhibitionNameEn = "" };
        var repository = new Mock<IExhibitionRepository>();
        var images = new Mock<IImageService>();
        images.Setup(s => s.ExistsAsync(It.IsAny<ImageId>())).ReturnsAsync(true);
        IPublishExhibitionHandler handler = new PublishExhibitionHandler(
            repository.Object, new Mock<IExhibitionDraftRepository>().Object, images.Object, new Mock<ILogger<PublishExhibitionHandler>>().Object,
                 new Mock<IUnitOfWork>().Object);

        // Act & Assert
        await Assert.ThrowsAsync<DomainException>(() => handler.HandleAsync(command));
        repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Handle_GivenAddFailure_RethrowsWithoutSaving()
    {
        // Arrange
        var command = CreateCommand();
        var repository = new Mock<IExhibitionRepository>();
        var images = new Mock<IImageService>();
        images.Setup(s => s.ExistsAsync(It.IsAny<ImageId>())).ReturnsAsync(true);
        var expected = new InvalidOperationException("Add failed");
        repository.Setup(r => r.AddAsync(It.IsAny<Exhibition>())).ThrowsAsync(expected);
        IPublishExhibitionHandler handler = new PublishExhibitionHandler(
            repository.Object, new Mock<IExhibitionDraftRepository>().Object, images.Object, new Mock<ILogger<PublishExhibitionHandler>>().Object,
                 new Mock<IUnitOfWork>().Object);

        // Act & Assert
        var actual = await Assert.ThrowsAsync<InvalidOperationException>(() => handler.HandleAsync(command));
        Assert.Same(expected, actual);
        repository.Verify(r => r.SaveAsync(), Times.Never);
    }
    [Fact]
    public async Task Handle_GivenMissingFrame_ThrowsWithoutWriting()
    {
        // Arrange
        var command = CreateCommand();
        var repository = new Mock<IExhibitionRepository>();
        var images = new Mock<IImageService>();
        images.Setup(s => s.ExistsAsync(new ImageId(command.MascotImageId))).ReturnsAsync(true);
        images.Setup(s => s.ExistsAsync(new ImageId(command.FrameImageId))).ReturnsAsync(false);
        IPublishExhibitionHandler handler = new PublishExhibitionHandler(
            repository.Object, new Mock<IExhibitionDraftRepository>().Object, images.Object,
            new Mock<ILogger<PublishExhibitionHandler>>().Object, new Mock<IUnitOfWork>().Object);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => handler.HandleAsync(command));
        repository.VerifyNoOtherCalls();
    }
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Handle_GivenInvalidThemeColor_ThrowsWithoutWriting(bool invalidSubject)
    {
        // Arrange
        var command = CreateCommand();
        var subject = command.Subjects[0];
        if (invalidSubject)
        {
            command.Subjects[0] = subject with { ButtonColor = "red" };
        }
        else
        {
            subject.Topics[0] = subject.Topics[0] with { TextColor = "red" };
        }
        var repository = new Mock<IExhibitionRepository>();
        var images = new Mock<IImageService>();
        images.Setup(s => s.ExistsAsync(It.IsAny<ImageId>())).ReturnsAsync(true);
        IPublishExhibitionHandler handler = new PublishExhibitionHandler(
            repository.Object, new Mock<IExhibitionDraftRepository>().Object, images.Object,
            new Mock<ILogger<PublishExhibitionHandler>>().Object, new Mock<IUnitOfWork>().Object);

        // Act & Assert
        await Assert.ThrowsAsync<DomainException>(() => handler.HandleAsync(command));
        repository.VerifyNoOtherCalls();
    }
}
