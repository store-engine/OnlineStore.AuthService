using Microsoft.AspNetCore.Identity;
using Moq;
using OnlineStore.AuthService.Core.Abstractions;
using OnlineStore.AuthService.Core.Exceptions.Registration;
using OnlineStore.AuthService.Core.Handlers.RegisterAdmin;
using OnlineStore.AuthService.Core.UnitTests.Helpers;
using OnlineStore.AuthService.Models;
using OnlineStore.CommonComponent.Constants;

namespace OnlineStore.AuthService.Core.UnitTests.RequestHandlers.RegisterAdmin;

public class RegisterAdminHandlerTests
{
    private Mock<IEmailService> emailServiceMock;
    private Mock<IProduserServiceWrapper> produserServiceMock;
    private ServiceProviderBuilder serviceProviderBuilder;
    private RegisterAdminHandler registerAdminHandler;

    public RegisterAdminHandlerTests()
    {
        serviceProviderBuilder = new ServiceProviderBuilder();

        emailServiceMock = new Mock<IEmailService>();
        emailServiceMock
            .Setup(x => x.SendEmail(It.IsAny<AuthUser>(), It.IsAny<Guid>()))
            .Returns(true);

        produserServiceMock = new Mock<IProduserServiceWrapper>();

        registerAdminHandler = new RegisterAdminHandler(
            serviceProviderBuilder.BuildServiceProvider(),
            emailServiceMock.Object,
            produserServiceMock.Object);
    }

    [Fact]
    public async Task Handle_WhenRegisterAdmin_ShouldReturnRegisterAdminResponse()
    {
        serviceProviderBuilder
            .UserManagerMock
                .Setup(x => x.CreateAsync(It.IsAny<AuthUser>(), It.IsAny<string>()))
                .ReturnsAsync(IdentityResult.Success);

        serviceProviderBuilder
            .UserManagerMock
                .Setup(x => x.GetUsersInRoleAsync(UserRoles.Admin))
                .ReturnsAsync(new List<AuthUser>());

        serviceProviderBuilder
            .UserManagerMock
                .Setup(x => x.GetRolesAsync(It.IsAny<AuthUser>()))
                .ReturnsAsync(new List<string> { UserRoles.Admin });

        var request = GetRegisterAdminRequest();

        var result = await registerAdminHandler.Handle(request, CancellationToken.None);
        Assert.NotNull(result);
        Assert.IsType<RegisterAdminResponse>(result);
        Assert.Equal("New user created succesfully.", result.result);        
    }

    [Fact]
    public async Task Handle_WhenUserExist_ShouldThrowException()
    {
        serviceProviderBuilder
            .UserManagerMock
                .Setup(x => x.FindByEmailAsync(It.IsAny<string>()))
                .ReturnsAsync(new AuthUser());

        var result = await Assert.ThrowsAsync<UserExistError>(async () => await registerAdminHandler.Handle(GetRegisterAdminRequest(), CancellationToken.None));
        Assert.Equal("User already exists!", result.Message);
    }

    [Fact]
    public async Task Handle_WhenAdminExist_ShouldThrowException()
    {
        serviceProviderBuilder
            .UserManagerMock
                .Setup(x => x.GetUsersInRoleAsync(UserRoles.Admin))
                .ReturnsAsync(new List<AuthUser>() { new AuthUser() });

        var result = await Assert.ThrowsAsync<AdminRegisteredError>(async () => await registerAdminHandler.Handle(GetRegisterAdminRequest(), CancellationToken.None));
        Assert.Equal("Admin is already registered!", result.Message);
    }

    [Fact]
    public async Task Handle_WhenDbNotEmpty_ShouldStillRegisterAdmin()
    {
        serviceProviderBuilder
            .UserManagerMock
                .Setup(x => x.Users)
                .Returns(new List<AuthUser>() { new AuthUser() }.AsQueryable);

        serviceProviderBuilder
            .UserManagerMock
                .Setup(x => x.GetUsersInRoleAsync(UserRoles.Admin))
                .ReturnsAsync(new List<AuthUser>() { });

        serviceProviderBuilder
            .UserManagerMock
                .Setup(x => x.CreateAsync(It.IsAny<AuthUser>(), It.IsAny<string>()))
                .ReturnsAsync(IdentityResult.Success);

        serviceProviderBuilder
            .UserManagerMock
                .Setup(x => x.GetRolesAsync(It.IsAny<AuthUser>()))
                .ReturnsAsync(new List<string> { UserRoles.Admin });

        var result = await registerAdminHandler.Handle(GetRegisterAdminRequest(), CancellationToken.None);
        Assert.Equal("New user created succesfully.", result.result);
    }

    [Fact]
    public async Task Handle_WhenUserNotCreated_ShouldThrowException()
    {
        serviceProviderBuilder
            .UserManagerMock
                .Setup(x => x.CreateAsync(It.IsAny<AuthUser>(), It.IsAny<string>()))
                .ReturnsAsync(IdentityResult.Failed());

        serviceProviderBuilder
            .UserManagerMock
                .Setup(x => x.GetUsersInRoleAsync(UserRoles.Admin))
                .ReturnsAsync(new List<AuthUser>());

        var request = GetRegisterAdminRequest();

        var result = await Assert.ThrowsAsync<Exception>(async () => await registerAdminHandler.Handle(GetRegisterAdminRequest(), CancellationToken.None));
        Assert.NotNull(result);
    }

    private RegisterAdminRequest GetRegisterAdminRequest()
        => new RegisterAdminRequest()
        {
            Username = "testName",
            Email = "test@test",
            Password = "testPsw",
            ConfirmedPassword = "testPsw"
        };
}
