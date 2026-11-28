using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OnlineStore.AuthService.Core.Abstractions;
using OnlineStore.AuthService.Core.Exceptions.Login;
using OnlineStore.AuthService.Core.Exceptions.Registration;
using OnlineStore.AuthService.Core.Handlers.ChangePassword;
using OnlineStore.AuthService.Core.Handlers.ConfirmEmail;
using OnlineStore.AuthService.Core.Handlers.Login;
using OnlineStore.AuthService.Core.Handlers.RegisterUser;
using OnlineStore.AuthService.DataAccess;
using OnlineStore.AuthService.Models;
using OnlineStore.CommonComponent.Constants;
using Testcontainers.PostgreSql;

namespace OnlineStore.AuthService.Core.IntegrationTests;

public sealed class AuthHandlersIntegrationTests : IAsyncLifetime
{
    private readonly PostgreSqlContainer _dbContainer = new PostgreSqlBuilder()
        .WithImage("postgres:16-alpine")
        .WithDatabase("auth_test_db")
        .WithUsername("auth_user")
        .WithPassword("auth_password")
        .Build();

    private ServiceProvider _serviceProvider = null!;

    public async Task InitializeAsync()
    {
        await _dbContainer.StartAsync();

        var services = new ServiceCollection();
        services.AddLogging();
        services.AddDbContext<AuthenticationDbContext>(options =>
            options.UseNpgsql(_dbContainer.GetConnectionString()));

        services
            .AddIdentity<AuthUser, IdentityRole>()
            .AddEntityFrameworkStores<AuthenticationDbContext>()
            .AddDefaultTokenProviders();

        services.AddSingleton<IConfiguration>(new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["JWT:ValidAudience"] = "test-audience",
                ["JWT:ValidIssuer"] = "test-issuer",
                ["JWT:Secret"] = "JWTAuthenticationHIGHsecuredPasswordVVVp1OH7Xzyr"
            })
            .Build());

        _serviceProvider = services.BuildServiceProvider();

        await ResetDatabaseAsync();
    }

    public async Task DisposeAsync()
    {
        await _dbContainer.DisposeAsync();
        await _serviceProvider.DisposeAsync();
    }

    [Fact]
    public async Task RegisterUser_CreatesConfirmedUser_WithUserRole()
    {
        await ResetDatabaseAsync();
        var handler = CreateRegisterUserHandler();

        var response = await handler.Handle(NewRegisterUserRequest("user1", "user1@test.local"), CancellationToken.None);

        Assert.Equal("New user created succesfully.", response.result);

        using var scope = _serviceProvider.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AuthUser>>();
        var user = await userManager.FindByEmailAsync("user1@test.local");
        Assert.NotNull(user);
        Assert.True(user!.EmailConfirmed);
        var roles = await userManager.GetRolesAsync(user);
        Assert.Contains(UserRoles.User, roles);
    }

    [Fact]
    public async Task RegisterUser_Throws_WhenEmailAlreadyExists()
    {
        await ResetDatabaseAsync();
        var handler = CreateRegisterUserHandler();
        await handler.Handle(NewRegisterUserRequest("user1", "duplicate@test.local"), CancellationToken.None);

        var exception = await Assert.ThrowsAsync<UserExistError>(() =>
            handler.Handle(NewRegisterUserRequest("user2", "duplicate@test.local"), CancellationToken.None));

        Assert.Equal("User with this email is already registered!", exception.Message);
    }

    [Fact]
    public async Task Login_ReturnsToken_ForConfirmedUser()
    {
        await ResetDatabaseAsync();
        await RegisterUserAsync("loginuser", "loginuser@test.local", "Password123!");
        var handler = CreateLoginHandler();

        var response = await handler.Handle(new LoginRequest
        {
            Email = "loginuser@test.local",
            Password = "Password123!"
        }, CancellationToken.None);

        Assert.False(string.IsNullOrWhiteSpace(response.tokenId));
        Assert.Contains(UserRoles.User, response.roles);
    }

    [Fact]
    public async Task Login_Throws_WhenPasswordInvalid()
    {
        await ResetDatabaseAsync();
        await RegisterUserAsync("badpass", "badpass@test.local", "Password123!");
        var handler = CreateLoginHandler();

        await Assert.ThrowsAsync<LoginError>(() => handler.Handle(new LoginRequest
        {
            Email = "badpass@test.local",
            Password = "WrongPass123!"
        }, CancellationToken.None));
    }

    [Fact]
    public async Task ChangePassword_UpdatesPassword_WhenCurrentPasswordValid()
    {
        await ResetDatabaseAsync();
        await RegisterUserAsync("changepass", "changepass@test.local", "Password123!");
        var changeHandler = CreateChangePasswordHandler();

        var response = await changeHandler.Handle(new ChangePasswordRequest
        {
            Username = "changepass",
            OldPassword = "Password123!",
            NewPassword = "NewPassword123!",
            ConfirmedNewPassword = "NewPassword123!"
        }, CancellationToken.None);

        Assert.True(response.result);

        var loginHandler = CreateLoginHandler();
        var login = await loginHandler.Handle(new LoginRequest
        {
            Email = "changepass@test.local",
            Password = "NewPassword123!"
        }, CancellationToken.None);
        Assert.False(string.IsNullOrWhiteSpace(login.tokenId));
    }

    [Fact]
    public async Task ChangePassword_Throws_WhenUserMissing()
    {
        await ResetDatabaseAsync();
        var handler = CreateChangePasswordHandler();

        var exception = await Assert.ThrowsAsync<Exception>(() => handler.Handle(new ChangePasswordRequest
        {
            Username = "unknown",
            OldPassword = "Password123!",
            NewPassword = "NewPassword123!",
            ConfirmedNewPassword = "NewPassword123!"
        }, CancellationToken.None));

        Assert.Equal("User does not exists!", exception.Message);
    }

    [Fact]
    public async Task ConfirmEmail_Succeeds_WhenTokenMatches()
    {
        await ResetDatabaseAsync();
        var tokenId = await SeedUnconfirmedUserAsync("confirm@test.local", "confirm-user", UserRoles.User);
        var handler = CreateConfirmEmailHandler();

        var response = await handler.Handle(new ConfirmEmailRequest
        {
            Email = "confirm@test.local",
            ConfirmationToken = tokenId.ToString()
        }, CancellationToken.None);

        Assert.True(response.isConfirmed);

        using var scope = _serviceProvider.CreateScope();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AuthUser>>();
        var user = await userManager.FindByEmailAsync("confirm@test.local");
        Assert.NotNull(user);
        Assert.True(user!.EmailConfirmed);
    }

    [Fact]
    public async Task ConfirmEmail_Throws_WhenTokenInvalid()
    {
        await ResetDatabaseAsync();
        await SeedUnconfirmedUserAsync("confirm-fail@test.local", "confirm-fail", UserRoles.User);
        var handler = CreateConfirmEmailHandler();

        await Assert.ThrowsAsync<EmailNotConfirmed>(() => handler.Handle(new ConfirmEmailRequest
        {
            Email = "confirm-fail@test.local",
            ConfirmationToken = Guid.NewGuid().ToString()
        }, CancellationToken.None));
    }

    private RegisterUserHandler CreateRegisterUserHandler() =>
        new(_serviceProvider, new StubEmailService(), new StubProducerService());

    private LoginHandler CreateLoginHandler() =>
        new(_serviceProvider.GetRequiredService<IConfiguration>(), _serviceProvider);

    private ChangePasswordHandler CreateChangePasswordHandler() =>
        new(_serviceProvider);

    private ConfirmEmailHandler CreateConfirmEmailHandler() =>
        new(_serviceProvider, new StubProducerService());

    private RegisterUserRequest NewRegisterUserRequest(string username, string email) =>
        new()
        {
            Username = username,
            Email = email,
            Password = "Password123!",
            ConfirmedPassword = "Password123!"
        };

    private async Task RegisterUserAsync(string username, string email, string password)
    {
        var handler = CreateRegisterUserHandler();
        await handler.Handle(new RegisterUserRequest
        {
            Username = username,
            Email = email,
            Password = password,
            ConfirmedPassword = password
        }, CancellationToken.None);
    }

    private async Task<Guid> SeedUnconfirmedUserAsync(string email, string userName, string role)
    {
        using var scope = _serviceProvider.CreateScope();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AuthUser>>();

        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(new IdentityRole(role));
        }

        var token = Guid.NewGuid();
        var user = new AuthUser
        {
            Email = email,
            UserName = userName,
            SecurityStamp = Guid.NewGuid().ToString(),
            ConfirmationTokenId = token,
            PasswordExpiration = DateTime.UtcNow.AddYears(5),
            EmailConfirmed = false
        };

        var createResult = await userManager.CreateAsync(user, "Password123!");
        if (!createResult.Succeeded)
        {
            throw new InvalidOperationException(string.Join(" | ", createResult.Errors.Select(e => e.Description)));
        }

        await userManager.AddToRoleAsync(user, role);
        return token;
    }

    private async Task ResetDatabaseAsync()
    {
        using var scope = _serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AuthenticationDbContext>();
        await dbContext.Database.EnsureDeletedAsync();
        await dbContext.Database.EnsureCreatedAsync();
    }

    private sealed class StubEmailService : IEmailService
    {
        public bool SendEmail(AuthUser user, Guid confirmationToken) => true;
    }

    private sealed class StubProducerService : IProduserServiceWrapper
    {
        public Task<bool> ProduceAsync<T>(T message) where T : class => Task.FromResult(true);
    }
}
