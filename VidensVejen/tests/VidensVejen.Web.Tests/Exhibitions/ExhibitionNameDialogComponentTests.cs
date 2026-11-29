namespace VidensVejen.Web.Tests.Exhibitions;

public class ExhibitionNameDialogComponentTests : BunitContext
{
    public ExhibitionNameDialogComponentTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddRadzenComponents();
    }

    [Theory]
    [InlineData("", "The sea")]
    [InlineData("Havet", " ")]
    public async Task Submit_GivenMissingName_ShowsValidation(string danish, string english)
    {
        // Arrange
        var cut = Render<ExhibitionNameDialogComponent>();
        cut.FindAll("input")[0].Change(danish);
        cut.FindAll("input")[1].Change(english);

        // Act
        await cut.Find("form").SubmitAsync();

        // Assert
        Assert.Contains("Skriv udstillingsnavnet", cut.Markup);
    }

    [Fact]
    public async Task Submit_GivenBothNames_ClosesWithModel()
    {
        // Arrange
        var dialog = Services.GetRequiredService<DialogService>();
        object? closed = null;
        dialog.OnClose += result => closed = result;
        _ = dialog.OpenAsync<ExhibitionNameDialogComponent>("Test");
        var cut = Render<ExhibitionNameDialogComponent>();
        cut.FindAll("input")[0].Change("Havet");
        cut.FindAll("input")[1].Change("The sea");

        // Act
        await cut.Find("form").SubmitAsync();

        // Assert
        var model = Assert.IsType<ExhibitionInputModel>(closed);
        Assert.Equal("Havet", model.ExhibitionName);
        Assert.Equal("The sea", model.ExhibitionNameEn);
    }
}
