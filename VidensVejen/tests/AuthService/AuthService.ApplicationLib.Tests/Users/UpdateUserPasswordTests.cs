using AuthService.ApplicationLib.Handlers.Users;
using AuthService.ApplicationLib.Repositories;
using AuthService.DomainLib.Entities;
using AuthService.FacadeLib.Commands.DTOs;
using AuthService.FacadeLib.Commands.Interfaces;
using Microsoft.Extensions.Logging;
using Moq;
using VidensVejen.SharedKernelLib.Exceptions;
using AuthService.ApplicationLib.Authentication;

namespace AuthService.ApplicationLib.Tests.Users;

public class UpdateUserPasswordTests
{

    [Theory]
    [InlineData(true, true)]
    [InlineData(true, false)]
    [InlineData(false, false)]
    public async Task Handle_GivenUserAndPassword_OnlySavesForValidCredentials(bool found, bool passwordMatches)
    {
        // Arrange
        var user = AuthUser.Create("sue@example.com", "old-hash", []);
        var repository = new Mock<IAuthUserRepository>();
        var passwords = new Mock<IPasswordHashService>();
        repository.Setup(r => r.GetAuthUserByIdAsync(user.Id)).ReturnsAsync(found ? user : null);
        passwords.Setup(s => s.Verify("old-password", "old-hash")).Returns(passwordMatches);
        passwords.Setup(s => s.Hash("new-password")).Returns("new-hash");
        byte[] version = [1, 2, 3];
        var command = new UpdateAuthUserPasswordCommand(user.Id.Value, "new-password", "old-password", version);
        IUpdateUserPasswordHandler handler = new UpdateUserPasswordHandler(
            repository.Object, passwords.Object, new Mock<ILogger<UpdateUserPasswordHandler>>().Object);

        // Act & Assert
        if (found == false)
        {
            await Assert.ThrowsAsync<NotFoundException>(() => handler.HandleAsync(command));
            passwords.VerifyNoOtherCalls();
        }
        else if (passwordMatches == false)
        {
            await Assert.ThrowsAsync<InvalidOperationException>(() => handler.HandleAsync(command));
            passwords.Verify(s => s.Hash(It.IsAny<string>()), Times.Never);
        }
        else
        {
            await handler.HandleAsync(command);
            Assert.Equal("new-hash", user.PasswordHash);
            repository.Verify(r => r.SetOriginalRowVersion(user, version), Times.Once);
        }

        repository.Verify(r => r.SaveAsync(), found && passwordMatches ? Times.Once() : Times.Never());
    }

    [Fact]
    public async Task Reset_GivenExistingUser_ChangesPasswordWithoutVerifyingOldPassword()
    {
        // Arrange
        var user = AuthUser.Create("user@example.com", "old-hash", []);
        var repository = new Mock<IAuthUserRepository>();
        repository.Setup(r => r.GetAuthUserByIdAsync(user.Id)).ReturnsAsync(user);
        var passwords = new Mock<IPasswordHashService>();
        passwords.Setup(s => s.Hash("new-password")).Returns("new-hash");
        byte[] version = [1, 2, 3];
        IUpdateUserPasswordHandler handler = new UpdateUserPasswordHandler(
            repository.Object, passwords.Object, new Mock<ILogger<UpdateUserPasswordHandler>>().Object);

        // Act
        await handler.ResetAsync(user.Id.Value, "new-password", version);

        // Assert
        Assert.Equal("new-hash", user.PasswordHash);
        passwords.Verify(s => s.Verify(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        passwords.Verify(s => s.Hash("new-password"), Times.Once);
        repository.Verify(r => r.SetOriginalRowVersion(user, version), Times.Once);
        repository.Verify(r => r.SaveAsync(), Times.Once);
    }

    [Fact]
    public async Task Reset_GivenUnknownUser_ThrowsWithoutHashingOrSaving()
    {
        // Arrange
        var repository = new Mock<IAuthUserRepository>();
        var passwords = new Mock<IPasswordHashService>();
        IUpdateUserPasswordHandler handler = new UpdateUserPasswordHandler(
            repository.Object, passwords.Object, new Mock<ILogger<UpdateUserPasswordHandler>>().Object);

        // Act
        await Assert.ThrowsAsync<NotFoundException>(() => handler.ResetAsync(Guid.NewGuid(), "new-password", [1, 2, 3]));

        // Assert
        passwords.VerifyNoOtherCalls();
        repository.Verify(r => r.SaveAsync(), Times.Never);
    }

    [Fact]
    public async Task Reset_GivenSaveFailure_RethrowsOriginalException()
    {
        // Arrange
        var user = AuthUser.Create("user@example.com", "old-hash", []);
        var repository = new Mock<IAuthUserRepository>();
        repository.Setup(r => r.GetAuthUserByIdAsync(user.Id)).ReturnsAsync(user);
        var passwords = new Mock<IPasswordHashService>();
        passwords.Setup(s => s.Hash("new-password")).Returns("new-hash");
        var expected = new InvalidOperationException("Save failed");
        repository.Setup(r => r.SaveAsync()).ThrowsAsync(expected);
        IUpdateUserPasswordHandler handler = new UpdateUserPasswordHandler(
            repository.Object, passwords.Object, new Mock<ILogger<UpdateUserPasswordHandler>>().Object);

        // Act
        var actual = await Assert.ThrowsAsync<InvalidOperationException>(() => handler.ResetAsync(user.Id.Value, "new-password", [1, 2, 3]));

        // Assert
        Assert.Same(expected, actual);
        passwords.Verify(s => s.Verify(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
    }
}
