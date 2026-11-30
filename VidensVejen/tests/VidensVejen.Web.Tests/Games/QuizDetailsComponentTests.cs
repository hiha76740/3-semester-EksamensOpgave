namespace VidensVejen.Web.Tests.Games;

public class QuizDetailsComponentTests : BunitContext
{
    public QuizDetailsComponentTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddRadzenComponents();
    }

    [Fact]
    public void Edit_GivenTitleAndInstruction_UpdatesModelAndNotifiesParent()
    {
        // Arrange
        var model = new QuizInputModel();
        var calls = 0;
        var cut = Render<QuizDetailsComponent>(p => p.Add(c => c.Model, model)
            .Add(c => c.Exhibitions, []).Add(c => c.Changed, () => calls++));

        // Act
        cut.FindComponents<RadzenTextBox>()[0].Find("input").Change("Affald");
        cut.FindComponents<RadzenTextArea>()[0].Find("textarea").Change("Vælg svar");

        // Assert
        Assert.Equal("Affald", model.Title);
        Assert.Equal("Vælg svar", model.Instruction);
        Assert.Equal(2, calls);
    }

    [Fact]
    public void Render_GivenLockedExhibition_DisplaysReadOnlyName()
    {
        // Act
        var cut = Render<QuizDetailsComponent>(p => p.Add(c => c.Model, new QuizInputModel())
            .Add(c => c.Exhibitions, []).Add(c => c.LockedExhibitionName, "Affaldsbyen"));

        // Assert
        Assert.Empty(cut.FindComponents<RadzenDropDown<Guid?>>());
        Assert.Equal("Affaldsbyen", cut.FindComponents<RadzenTextBox>()[^1].Instance.Value);
        Assert.True(cut.FindComponents<RadzenTextBox>()[^1].Instance.ReadOnly);
    }
}
