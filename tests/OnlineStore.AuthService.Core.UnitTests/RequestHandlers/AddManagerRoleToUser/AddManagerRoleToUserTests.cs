using Microsoft.AspNetCore.Identity;
using Moq;
using OnlineStore.AuthService.Core.Abstractions;
using OnlineStore.AuthService.Core.Exceptions.User;
using OnlineStore.AuthService.Core.Handlers.AddManagerRoleToUser;
using OnlineStore.AuthService.Core.UnitTests.Helpers;
using OnlineStore.CommonComponent.Constants;

namespace OnlineStore.AuthService.Core.UnitTests.RequestHandlers.AddManagerRoleToUser;

public class AddManagerRoleToUserTests
{
    private Mock<IProduserServiceWrapper> produserServiceMock;
    private ServiceProviderBuilder serviceProviderBuilder;
    private AddManagerRoleToUserHandler addManagerRoleToUserHandlerHandler;

    public AddManagerRoleToUserTests()
    {
        serviceProviderBuilder = new ServiceProviderBuilder();

        produserServiceMock = new Mock<IProduserServiceWrapper>();

        addManagerRoleToUserHandlerHandler = new AddManagerRoleToUserHandler(
            serviceProviderBuilder.BuildServiceProvider(),
            produserServiceMock.Object);
    }

    [Fact]
    public async Task Handle_AddManagerRoleToUser_ShouldReturnAddManagerRoleToUserResponse()
    {
        serviceProviderBuilder
            .UserManagerMock
                .Setup(x => x.Users)
                .Returns(new List<Models.AuthUser>()
                {
                    GetAuthUser()
                }
                .AsQueryable());

        serviceProviderBuilder
            .UserManagerMock
                .Setup(x => x.AddToRoleAsync(It.IsAny<Models.AuthUser>(), UserRoles.Manager))
                .ReturnsAsync(IdentityResult.Success);

        var request = GetAddManagerRoleToUserRequest();

        var result = await addManagerRoleToUserHandlerHandler.Handle(request, CancellationToken.None);
        Assert.NotNull(result);
        Assert.IsType<AddManagerRoleToUserResponse>(result);
        Assert.True(result.result);
    }

    [Fact]
    public async Task Handle_WhenUserExist_ShouldThrowUserNotFoundError()
    {
        var request = GetAddManagerRoleToUserRequest();

        var result = await Assert.ThrowsAsync<UserNotFoundError>(
            async () => await addManagerRoleToUserHandlerHandler.Handle(request, CancellationToken.None));

        Assert.Equal("User not found.", result.Message);
    }

    [Fact]
    public async Task Handle_WhenResultNotSucceeded_ShouldThrowRoleAssignError()
    {
        serviceProviderBuilder
            .UserManagerMock
                .Setup(x => x.Users)
                .Returns(new List<Models.AuthUser>()
                {
                    GetAuthUser()
                }
                .AsQueryable());

        serviceProviderBuilder
            .UserManagerMock
                .Setup(x => x.AddToRoleAsync(It.IsAny<Models.AuthUser>(), UserRoles.Manager))
                .ReturnsAsync(IdentityResult.Failed());

        var request = GetAddManagerRoleToUserRequest();

        var result = await Assert.ThrowsAsync<RoleAssignError>(
                    async () => await addManagerRoleToUserHandlerHandler.Handle(request, CancellationToken.None));

        Assert.Equal("Role assign error.", result.Message);
    }

    private AddManagerRoleToUserRequest GetAddManagerRoleToUserRequest()
        => new AddManagerRoleToUserRequest()
        {
            Id = "24c8e88f-da5c-4356-8dd3-8eb8a8f7187c"
        };

    private Models.AuthUser GetAuthUser()
        =>  new Models.AuthUser
        {
            Id = "24c8e88f-da5c-4356-8dd3-8eb8a8f7187c",
            UserName = "testuser",
            Email = "testuser@test"
        };
}
