using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using OnlineStore.AuthService.Core.Abstractions;
using OnlineStore.AuthService.Core.Exceptions.Registration;
using OnlineStore.AuthService.Models;
using OnlineStore.CommonComponent.Constants;
using OnlineStore.CommonComponent.Kafka.Events.UserEvent;

namespace OnlineStore.AuthService.Core.Handlers.RegisterUser;

public class RegisterUserHandler: IRequestHandler<RegisterUserRequest, RegisterUserResponse>
{
    private readonly UserManager<AuthUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    private readonly IServiceProvider serviceProvider;
    private readonly IEmailService _emailService;
    private readonly IProduserServiceWrapper produserService;

    public RegisterUserHandler(
        IServiceProvider serviceProvider,
        IEmailService emailService,
        IProduserServiceWrapper produserService
        )
    {
        _emailService = emailService;
        this.serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
        this.produserService = produserService ?? throw new ArgumentNullException(nameof(produserService));

        var serviceScope = this.serviceProvider.GetRequiredService<IServiceScopeFactory>()
                        .CreateScope();
        _userManager = serviceScope.ServiceProvider.GetService<UserManager<AuthUser>>()
                       ?? throw new InvalidOperationException("UserManager not found.");
        _roleManager = serviceScope.ServiceProvider.GetService<RoleManager<IdentityRole>>()
                       ?? throw new InvalidOperationException("RoleManager not found.");
    }

    public async Task<RegisterUserResponse> Handle(RegisterUserRequest request, CancellationToken cancellationToken)
    {
        var emailExists = await _userManager.FindByEmailAsync(request.Email);
        if (emailExists != null)
            throw new UserExistError("User with this email is already registered!");

        var confirmationTokenId = Guid.NewGuid();

        AuthUser user = new()
        {
            Email = request.Email,
            SecurityStamp = Guid.NewGuid().ToString(),
            UserName = request.Username,
            ConfirmationTokenId = confirmationTokenId,
            PasswordExpiration = DateTime.UtcNow.AddYears(10)
        };

        var result = await _userManager.CreateAsync(user, request.Password);

        if (!result.Succeeded)
        {
            var msg = string.Join("\r\n", result.Errors.Select(x => x.Description));
            throw new Exception(msg);
        }

        if (!await _roleManager.RoleExistsAsync(UserRoles.User))
            await _roleManager.CreateAsync(new IdentityRole(UserRoles.User));
        if (!await _roleManager.RoleExistsAsync(UserRoles.User))
            await _roleManager.CreateAsync(new IdentityRole(UserRoles.User));

        if (await _roleManager.RoleExistsAsync(UserRoles.User))
        {
            await _userManager.AddToRoleAsync(user, UserRoles.User);
        }
        if (await _roleManager.RoleExistsAsync(UserRoles.User))
        {
            await _userManager.AddToRoleAsync(user, UserRoles.User);
        }

        var confirmationToken = await _userManager.GenerateEmailConfirmationTokenAsync(user);
        
        user.EmailConfirmed = true;
        var emailConfirmedEvent = new EmailConfermedEvent()
        {
            Email = request.Email,
            UserId = Guid.Parse(user.Id),
            UserName = user.UserName ?? throw new InvalidOperationException("UserName cannot be null."),
            RoleName = (await _userManager.GetRolesAsync(user)).FirstOrDefault() ?? throw new InvalidOperationException("RoleName cannot be null.")
        };
        var produserResult = await this.produserService.ProduceAsync(emailConfirmedEvent);
        await _userManager.UpdateAsync(user);

        return new RegisterUserResponse("New user created succesfully.");
    }
}
