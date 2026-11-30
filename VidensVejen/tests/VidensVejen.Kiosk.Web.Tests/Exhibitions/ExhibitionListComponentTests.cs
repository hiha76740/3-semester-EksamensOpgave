namespace VidensVejen.Kiosk.Web.Tests.Exhibitions;

public class ExhibitionListComponentTests : BunitContext
{
    public ExhibitionListComponentTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddRadzenComponents();
    }

    [Fact]
    public async Task Select_GivenExhibition_NotifiesParentAndResetsSelection()
    {
        // Arrange
        var id = Guid.NewGuid();
        Guid? opened = null;
        var cut = Render<ExhibitionListComponent>(p => p
            .Add(c => c.Items, [new ExhibitionNameResponse(id, "Affald", [])])
            .Add(c => c.Open, value => opened = value));
        var dropdown = cut.FindComponent<RadzenDropDown<Guid?>>();

        // Act
        await cut.InvokeAsync(() => dropdown.Instance.ValueChanged.InvokeAsync(id));

        // Assert
        Assert.Equal(id, opened);
        Assert.Null(cut.FindComponent<RadzenDropDown<Guid?>>().Instance.Value);
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, true)]
    public void Render_GivenBusyOrEmpty_DisablesSelection(bool busy, bool empty)
    {
        // Act
        var cut = Render<ExhibitionListComponent>(p => p
            .Add(c => c.Busy, busy)
            .Add(c => c.Items, empty ? [] : new[] { new ExhibitionNameResponse(Guid.NewGuid(), "Affald", []) }));

        // Assert
        Assert.True(cut.FindComponent<RadzenDropDown<Guid?>>().Instance.Disabled);
    }

    [Fact]
    public void Reload_GivenClick_NotifiesParent()
    {
        // Arrange
        var calls = 0;
        var cut = Render<ExhibitionListComponent>(p => p.Add(c => c.Reload, () => calls++));

        // Act
        cut.Find("button").Click();

        // Assert
        Assert.Equal(1, calls);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("00000000-0000-0000-0000-000000000000")]
    public async Task Select_GivenMissingId_DoesNotOpen(string? value)
    {
        // Arrange
        var calls = 0;
        var cut = Render<ExhibitionListComponent>(p => p.Add(c => c.Open, _ => calls++));
        Guid? id = value == null ? null : Guid.Parse(value);

        // Act
        await cut.InvokeAsync(() => cut.FindComponent<RadzenDropDown<Guid?>>().Instance.ValueChanged.InvokeAsync(id));

        // Assert
        Assert.Equal(0, calls);
    }
}
