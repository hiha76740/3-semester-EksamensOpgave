namespace VidensVejen.Web.Tests.Users;

public class CreateUserFormComponentTests : BunitContext
{
    public CreateUserFormComponentTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddRadzenComponents();
    }

    [Fact]
    public async Task Submit_GivenEmptyFields_ShowsValidationWithoutSubmitting()
    {
        // Arrange
        var submitted = false;
        var cut = Render<CreateUserFormComponent>(parameter => parameter.Add(c => c.Model, new CreateUserInputModel())
            .Add(c => c.Permissions, []).Add(c => c.SubmitCallback, _ => submitted = true));

        // Act
        await cut.Find("form").SubmitAsync();

        // Assert
        Assert.False(submitted);
        Assert.Contains("Indtast fornavn", cut.Markup);
        Assert.Contains("Indtast e-mail", cut.Markup);
    }

    [Fact]
    public async Task Submit_GivenValidFields_SubmitsSameModel()
    {
        // Arrange
        var model = new CreateUserInputModel { Firstname = "Sue", Surname = "Storm", Email = "sue@example.com", Password = "password" };
        CreateUserInputModel? submitted = null;
        var cut = Render<CreateUserFormComponent>(parameter => parameter.Add(c => c.Model, model)
            .Add(c => c.Permissions, []).Add(c => c.SubmitCallback, value => submitted = value));

        // Act
        await cut.Find("form").SubmitAsync();

        // Assert
        Assert.Same(model, submitted);
    }
}
