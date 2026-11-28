//using Events.UserModels;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using OnlineStore.AuthService.Core.Abstractions;
using OnlineStore.AuthService.Core.Exceptions.Registration;
using OnlineStore.AuthService.Models;
using OnlineStore.CommonComponent.Kafka.Events.UserEvent;

namespace OnlineStore.AuthService.Core.Handlers.ConfirmEmail;

public class ConfirmEmailHandler : IRequestHandler<ConfirmEmailRequest, ConfirmEmailResponse>
{
    private readonly UserManager<AuthUser> _userManager;
    private readonly IServiceProvider serviceProvider;
    private readonly IProduserServiceWrapper produserService;

    public ConfirmEmailHandler(IServiceProvider serviceProvider, IProduserServiceWrapper produserService)
    {
        this.serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
        this.produserService = produserService ?? throw new ArgumentNullException(nameof(produserService));

        var serviceScope = this.serviceProvider.GetRequiredService<IServiceScopeFactory>().CreateScope();
        _userManager = serviceScope.ServiceProvider.GetService<UserManager<AuthUser>>()
                        ?? throw new InvalidOperationException("UserManager<AuthUser> cannot be null.");
    }

    public async Task<ConfirmEmailResponse> Handle(ConfirmEmailRequest request, CancellationToken cancellationToken)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user == null)
            throw new UserNotExistError("User does not exist!");
        if (user.EmailConfirmed)
            throw new EmailAlreadyConfirmed("Email is already confirmed!");

        var result = user.ConfirmationTokenId == Guid.Parse(request.ConfirmationToken) ? IdentityResult.Success : IdentityResult.Failed();
        user.EmailConfirmed = result.Succeeded;

        var emailConfirmedEvent = new EmailConfermedEvent()
        {
            Email = request.Email,
            UserId = Guid.Parse(user.Id),
            UserName = user.UserName ?? throw new InvalidOperationException("UserName cannot be null."),
            RoleName = (await _userManager.GetRolesAsync(user)).FirstOrDefault() ?? throw new InvalidOperationException("RoleName cannot be null.")
        };

        if (result.Succeeded)
        {
            var produserResult = await this.produserService.ProduceAsync(emailConfirmedEvent);
            await _userManager.UpdateAsync(user);
        }
        else
        {
            throw new EmailNotConfirmed("Email confirmation failed!");
        }

        return new ConfirmEmailResponse(result.Succeeded);
    }
}
