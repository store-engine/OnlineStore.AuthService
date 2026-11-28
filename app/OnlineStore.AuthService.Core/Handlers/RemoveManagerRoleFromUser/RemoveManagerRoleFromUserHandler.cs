using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using OnlineStore.AuthService.Core.Abstractions;
using OnlineStore.AuthService.Core.Exceptions.User;
using OnlineStore.AuthService.Models;
using OnlineStore.CommonComponent.Constants;
using OnlineStore.CommonComponent.Kafka.Events.UserEvent;

namespace OnlineStore.AuthService.Core.Handlers.RemoveManagerRoleFromUser;

public class RemoveManagerRoleFromUserHandler: IRequestHandler<RemoveManagerRoleFromUserRequest, RemoveManagerRoleFromUserResponse>
{
    private readonly IServiceProvider serviceProvider;
    private readonly UserManager<AuthUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly IProduserServiceWrapper _produserService;

    public RemoveManagerRoleFromUserHandler(IServiceProvider serviceProvider, IProduserServiceWrapper produserService)
    {
        this.serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));

        var serviceScope = this.serviceProvider.GetRequiredService<IServiceScopeFactory>()
                        .CreateScope();
        _userManager = serviceScope.ServiceProvider.GetService<UserManager<AuthUser>>()
                       ?? throw new InvalidOperationException("UserManager not found.");
        _roleManager = serviceScope.ServiceProvider.GetService<RoleManager<IdentityRole>>()
                       ?? throw new InvalidOperationException("RoleManager not found.");
        _produserService = produserService ?? throw new ArgumentNullException();
    }

    public async Task<RemoveManagerRoleFromUserResponse> Handle(RemoveManagerRoleFromUserRequest request, CancellationToken cancellationToken)
    {
        var user = _userManager.Users.SingleOrDefault(x => x.Id == request.Id);
        if (user == null)
        {
            throw new UserNotFoundError("User not found.");
        }

        var result = await _userManager.RemoveFromRoleAsync(user, UserRoles.Manager);
        if (!result.Succeeded)
        {
            throw new RoleAssignError("Role assign error.");
        }
        else
        {
            var userRoleUpdateEvent = new UserRoleUpdatedEvent()
            {
                UserId = Guid.Parse(user.Id),
                RoleName = UserRoles.User
            };

            var produserResult = await this._produserService.ProduceAsync(userRoleUpdateEvent);
        }

        return new RemoveManagerRoleFromUserResponse(true);
    }
}