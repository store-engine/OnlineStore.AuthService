using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using OnlineStore.AuthService.Core.Abstractions;
using OnlineStore.AuthService.Core.Exceptions.User;
using OnlineStore.AuthService.Models;
using OnlineStore.CommonComponent.Constants;
using OnlineStore.CommonComponent.Kafka.Events.UserEvent;

namespace OnlineStore.AuthService.Core.Handlers.AddManagerRoleToUser;

public class AddManagerRoleToUserHandler : IRequestHandler<AddManagerRoleToUserRequest, AddManagerRoleToUserResponse>
{
    private readonly IServiceProvider serviceProvider;
    private readonly UserManager<AuthUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly IProduserServiceWrapper _produserService;

    public AddManagerRoleToUserHandler(IServiceProvider serviceProvider, IProduserServiceWrapper produserService)
    {
        this.serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));

        var serviceScope = this.serviceProvider.GetRequiredService<IServiceScopeFactory>()
                        .CreateScope();
        _userManager = serviceScope.ServiceProvider.GetService<UserManager<AuthUser>>()
                       ?? throw new InvalidOperationException("UserManager not found.");
        _roleManager = serviceScope.ServiceProvider.GetService<RoleManager<IdentityRole>>()
                       ?? throw new InvalidOperationException("RoleManager not found.");
        _produserService = produserService ?? throw new ArgumentNullException(nameof(produserService));
    }

    public async Task<AddManagerRoleToUserResponse> Handle(AddManagerRoleToUserRequest request, CancellationToken cancellationToken)
    {
        var user = _userManager.Users.SingleOrDefault(x => x.Id == request.Id);
        if (user == null)
        {
            throw new UserNotFoundError("User not found.");
        }

        var role = await _roleManager.FindByNameAsync(UserRoles.Manager);

        if (role == null)
        {
            await _roleManager.CreateAsync(new IdentityRole(UserRoles.Manager));
        }

        var result = await _userManager.AddToRoleAsync(user, UserRoles.Manager);

        if (!result.Succeeded)
        {
            throw new RoleAssignError("Role assign error.");
        }
        else
        {
            var userRoleUpdateEvent = new UserRoleUpdatedEvent()
            {
                UserId = Guid.Parse(user.Id),
                RoleName = UserRoles.Manager
            };

            var produserResult = await this._produserService.ProduceAsync(userRoleUpdateEvent);
        }

        return new AddManagerRoleToUserResponse(true);
    }
}
