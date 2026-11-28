using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OnlineStore.AuthService.Models;
using OnlineStore.CommonComponent.Constants;

namespace OnlineStore.AuthService.Core.Handlers.GetUsers;

public class GetUsersHandler : IRequestHandler<GetUsersRequest, IQueryable<GetUserResponse>>
{
    private readonly UserManager<AuthUser> _userManager;

    private readonly IConfiguration _configuration;
    private readonly IServiceProvider serviceProvider;

    public GetUsersHandler(
        IConfiguration configuration,
        IServiceProvider serviceProvider
        )
    {
        _configuration = configuration;
        this.serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));

        var serviceScope = this.serviceProvider.GetRequiredService<IServiceScopeFactory>()
                        .CreateScope();
        _userManager = serviceScope.ServiceProvider.GetService<UserManager<AuthUser>>()
                       ?? throw new InvalidOperationException("UserManager<AuthUser> cannot be null.");
    }

    public async Task<IQueryable<GetUserResponse>> Handle(GetUsersRequest request, CancellationToken cancellationToken)
    {
        var managers = await _userManager.GetUsersInRoleAsync(UserRoles.Manager);
        var users = await _userManager.GetUsersInRoleAsync(UserRoles.User);

        var managerResponses = managers.Select(x => new GetUserResponse()
        {
            Id = x.Id,
            UserName = x.UserName ?? string.Empty,
            Email = x.Email ?? string.Empty,
            EmailConfirmed = x.EmailConfirmed,
            Role = UserRoles.Manager
        });

        var userResponses = users.Select(x => new GetUserResponse()
        {
            Id = x.Id,
            UserName = x.UserName ?? string.Empty,
            Email = x.Email ?? string.Empty,
            EmailConfirmed = x.EmailConfirmed,
            Role = UserRoles.User
        });

        userResponses = userResponses.Where(x => !managerResponses.Any(y => y.Email == x.Email));

        var result = managerResponses.Union(userResponses).OrderBy(x => x.Email);

        return result.AsQueryable();
    }
}
