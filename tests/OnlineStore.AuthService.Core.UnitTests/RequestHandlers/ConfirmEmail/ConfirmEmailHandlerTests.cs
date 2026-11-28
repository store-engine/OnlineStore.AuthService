using Microsoft.Extensions.Options;
using Moq;
using OnlineStore.AuthService.Core.Abstractions;
using OnlineStore.AuthService.Core.Exceptions.Registration;
using OnlineStore.AuthService.Core.Handlers.ConfirmEmail;
using OnlineStore.AuthService.Core.UnitTests.Helpers;
using OnlineStore.AuthService.Models;
using OnlineStore.CommonComponent.Kafka.Events.UserEvent;
using OnlineStore.CommonComponent.Kafka.Models;
using OnlineStore.CommonComponent.Kafka.Services;

namespace OnlineStore.AuthService.Core.UnitTests.RequestHandlers.ConfirmEmail;

public class ConfirmEmailHandlerTests
{
    private ServiceProviderBuilder serviceProviderBuilder;
    private ConfirmEmailHandler confirmEmailHandler;
    private Mock<IProduserServiceWrapper> produserServiceWrapperMock;

    public ConfirmEmailHandlerTests()
    {
        serviceProviderBuilder = new ServiceProviderBuilder();

        var configData = new KafkaConfiguration
        {
            Brokers = "test",
            ConsumerGroup = "test",
            Key = "test",
            SchemaRegistryUrl = "",
            Topic = ""
        };

        var kafkaConfigMock = new Mock<IOptions<KafkaConfiguration>>();
        kafkaConfigMock.Setup(x => x.Value).Returns(configData);

        var produser = new ProduserService(kafkaConfigMock.Object);

        produserServiceWrapperMock = new Mock<IProduserServiceWrapper>();
        produserServiceWrapperMock
            .Setup(x => x.ProduceAsync(It.IsAny<EmailConfermedEvent>()))
            .ReturnsAsync(true);

        confirmEmailHandler = new ConfirmEmailHandler(serviceProviderBuilder.BuildServiceProvider(), produserServiceWrapperMock.Object);
    }

    [Fact]
    public async Task Handle_WhenEmailConfiermed_ShouldReturnConfirmEmailResponse()
    {
        var user = GetAuthUser();

        serviceProviderBuilder
            .UserManagerMock
                .Setup(x => x.FindByEmailAsync(It.IsAny<string>()))
                .ReturnsAsync(user);

        serviceProviderBuilder
            .UserManagerMock
                .Setup(x => x.GetRolesAsync(user))
                .ReturnsAsync(new List<string> { "Manager" });

        var request = GetConfirmEmailRequest();
        request.ConfirmationToken = user.ConfirmationTokenId.ToString();

        var result = await confirmEmailHandler.Handle(request, CancellationToken.None);

        Assert.NotNull(result);
        Assert.IsType<ConfirmEmailResponse>(result);
        Assert.True(result.isConfirmed);
    }

    [Fact]
    public async Task Handle_WhenUserNotExist_ShouldThrowException()
    {
        var result = await Assert.ThrowsAsync<UserNotExistError>(async () => await confirmEmailHandler.Handle(GetConfirmEmailRequest(), CancellationToken.None));
        Assert.Equal("User does not exist!", result.Message);
    }

    [Fact]
    public async Task Handle_WhenConfirmationTokenInvalid_ShouldThrowException()
    {
        var user = GetAuthUser();

        serviceProviderBuilder
            .UserManagerMock
                .Setup(x => x.FindByEmailAsync(It.IsAny<string>()))
                .ReturnsAsync(user);

        serviceProviderBuilder
            .UserManagerMock
                .Setup(x => x.GetRolesAsync(user))
                .ReturnsAsync(new List<string> { "Manager" });

        var request = GetConfirmEmailRequest();

        var result = await Assert.ThrowsAsync<EmailNotConfirmed>(async () => await confirmEmailHandler.Handle(request, CancellationToken.None));
        Assert.Equal("Email confirmation failed!", result.Message);
    }

    private ConfirmEmailRequest GetConfirmEmailRequest()
        => new ConfirmEmailRequest()
        {
            Email = "test@test",
            ConfirmationToken = Guid.NewGuid().ToString()
        };

    private AuthUser GetAuthUser()
        => new AuthUser()
        {
            Id = Guid.NewGuid().ToString(),
            UserName = "testName",
            EmailConfirmed = false,
            AccessFailedCount = 0,
            PasswordExpiration = DateTime.UtcNow.AddYears(10),
            ConfirmationTokenId = Guid.NewGuid()
        };
}
