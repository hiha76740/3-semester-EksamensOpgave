using AuthService.ApplicationLib.Handlers.Users;
using AuthService.ApplicationLib.Repositories;
using AuthService.DomainLib.Entities;
using AuthService.FacadeLib.Commands.DTOs;
using AuthService.FacadeLib.Commands.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using VidensVejen.SharedKernelLib.Exceptions;

namespace AuthService.ApplicationLib.Tests.Users;

public class UpdateUserPermissionsTests
{

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Handle_GivenPermissionIds_SavesEmptyListOrRejectsUnknownPermission(bool unknownPermission)
    {
        // Arrange
        var user = AuthUser.Create("sue@example.com", "hash", []);
        var repository = new Mock<IAuthUserRepository>();
        var permissions = new Mock<IPermissionRepository>();
        repository.Setup(r => r.GetAuthUserByIdAsync(user.Id)).ReturnsAsync(user);
        byte[] version = [1, 2, 3];
        List<Guid> permissionIds = [];
        if (unknownPermission)
        {
            permissionIds.Add(Guid.NewGuid());
        }
        IUpdateUserPermissionsHandler handler = new UpdateUserPermissionsHandler(
            repository.Object, permissions.Object, new Mock<ILogger<UpdateUserPermissionsHandler>>().Object);
        var command = new UpdateAuthUserPermissionsCommand(user.Id.Value, permissionIds, version);

        // Act & Assert
        if (unknownPermission)
        {
            await Assert.ThrowsAsync<NotFoundException>(() => handler.HandleAsync(command));
            repository.Verify(r => r.SaveAsync(), Times.Never);
            repository.Verify(r => r.SetOriginalRowVersion(It.IsAny<AuthUser>(), It.IsAny<byte[]>()), Times.Never);
        }
        else
        {
            var result = await handler.HandleAsync(command);
            Assert.Empty(user.Permissions);
            Assert.NotNull(result);
            repository.Verify(r => r.SetOriginalRowVersion(user, version), Times.Once);
            repository.Verify(r => r.SaveAsync(), Times.Once);
        }
    }

    [Fact]
    public async Task Handle_GivenChangedPermissions_AddsNewRemovesOldAndKeepsUnchanged()
    {
        // Arrange
        var removed = new AccessPermission("User.Delete");
        var kept = new AccessPermission("User.Read");
        var added = new AccessPermission("Game.Publish");
        var user = AuthUser.Create("user@example.com", "hash", [removed, kept]);
        var repository = new Mock<IAuthUserRepository>();
        repository.Setup(r => r.GetAuthUserByIdAsync(user.Id)).ReturnsAsync(user);
        var permissions = new Mock<IPermissionRepository>();
        permissions.Setup(r => r.GetPermissionByIdAsync(kept.Id)).ReturnsAsync(kept);
        permissions.Setup(r => r.GetPermissionByIdAsync(added.Id)).ReturnsAsync(added);
        var command = new UpdateAuthUserPermissionsCommand(user.Id.Value, [kept.Id.Value, added.Id.Value], [1, 2, 3]);
        IUpdateUserPermissionsHandler handler = new UpdateUserPermissionsHandler(
            repository.Object, permissions.Object, NullLogger<UpdateUserPermissionsHandler>.Instance);

        // Act
        var result = await handler.HandleAsync(command);

        // Assert
        Assert.Contains(kept, user.Permissions);
        Assert.Contains(added, user.Permissions);
        Assert.DoesNotContain(removed, user.Permissions);
        Assert.Equal(2, user.Permissions.Count);
        Assert.Equal(2, result.Permissions.Count);
        repository.Verify(r => r.SetOriginalRowVersion(user, command.RowVersion), Times.Once);
        repository.Verify(r => r.SaveAsync(), Times.Once);
    }

    [Fact]
    public async Task Handle_GivenEmptyPermissions_RemovesAllExistingPermissions()
    {
        // Arrange
        var permission = new AccessPermission("User.Read");
        var user = AuthUser.Create("user@example.com", "hash", [permission]);
        var repository = new Mock<IAuthUserRepository>();
        repository.Setup(r => r.GetAuthUserByIdAsync(user.Id)).ReturnsAsync(user);
        var permissions = new Mock<IPermissionRepository>();
        IUpdateUserPermissionsHandler handler = new UpdateUserPermissionsHandler(
            repository.Object, permissions.Object, NullLogger<UpdateUserPermissionsHandler>.Instance);

        // Act
        var result = await handler.HandleAsync(new UpdateAuthUserPermissionsCommand(user.Id.Value, [], [1, 2, 3]));

        // Assert
        Assert.Empty(user.Permissions);
        Assert.Empty(result.Permissions);
        permissions.VerifyNoOtherCalls();
        repository.Verify(r => r.SaveAsync(), Times.Once);
    }
}
