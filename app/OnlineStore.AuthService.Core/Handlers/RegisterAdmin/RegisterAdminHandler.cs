using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using OnlineStore.AuthService.Models;
using OnlineStore.AuthService.Core.Abstractions;
using OnlineStore.CommonComponent.Constants;
using OnlineStore.AuthService.Core.Exceptions.Registration;
using OnlineStore.CommonComponent.Kafka.Events.UserEvent;

namespace OnlineStore.AuthService.Core.Handlers.RegisterAdmin;

public class RegisterAdminHandler : IRequestHandler<RegisterAdminRequest, RegisterAdminResponse>
{
    private readonly UserManager<AuthUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    private readonly IServiceProvider serviceProvider;
    private readonly IEmailService _emailService;
    private readonly IProduserServiceWrapper produserService;

    public RegisterAdminHandler(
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

    public async Task<RegisterAdminResponse> Handle(RegisterAdminRequest request, CancellationToken cancellationToken)
    {
        var userExists = await _userManager.FindByEmailAsync(request.Email);
        if (userExists != null)
            throw new UserExistError("User already exists!");

        var admins = await _userManager.GetUsersInRoleAsync(UserRoles.Admin);
        if (admins.Any())
        {
            throw new AdminRegisteredError("Admin is already registered!");
        }

        var confirmationTokenId = Guid.NewGuid();

        var user = new AuthUser()
        {
            Email = request.Email,
            SecurityStamp = Guid.NewGuid().ToString(),
            UserName = request.Username,
            PasswordExpiration = DateTime.UtcNow.AddYears(10),
            ConfirmationTokenId = confirmationTokenId
        };

        var result = await _userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
        {
            var msg = string.Join("\r\n", result.Errors.Select(x => x.Description));
            throw new Exception(msg);
        }

        if (!await _roleManager.RoleExistsAsync(UserRoles.Admin))
            await _roleManager.CreateAsync(new IdentityRole(UserRoles.Admin));
        if (!await _roleManager.RoleExistsAsync(UserRoles.Admin))
            await _roleManager.CreateAsync(new IdentityRole(UserRoles.Admin));

        if (await _roleManager.RoleExistsAsync(UserRoles.Admin))
        {
            await _userManager.AddToRoleAsync(user, UserRoles.Admin);
        }
        if (await _roleManager.RoleExistsAsync(UserRoles.Admin))
        {
            await _userManager.AddToRoleAsync(user, UserRoles.Admin);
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

        return new RegisterAdminResponse("New user created succesfully.");
    }
}
