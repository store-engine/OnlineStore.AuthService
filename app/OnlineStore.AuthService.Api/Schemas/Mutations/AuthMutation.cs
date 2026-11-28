using HotChocolate.Authorization;
using MediatR;
using OnlineStore.AuthService.Api.Constants;
using OnlineStore.AuthService.Core.Handlers.ChangePassword;
using OnlineStore.AuthService.Core.Handlers.ConfirmEmail;
using OnlineStore.AuthService.Core.Handlers.Login;
using OnlineStore.AuthService.Core.Handlers.RegisterAdmin;
using OnlineStore.AuthService.Core.Handlers.RegisterManager;
using OnlineStore.AuthService.Core.Handlers.RegisterUser;
using OnlineStore.CommonComponent.Constants;

namespace OnlineStore.AuthService.Api.Schemas.Mutations;

[ExtendObjectType(ServiceConstants.CommonMutationType)]
public class AuthMutation
{
    private readonly IMediator _mediator;

    public AuthMutation(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task<RegisterUserResponse> RegisterUser(RegisterUserRequest request, CancellationToken cancellationToken)
    {
        return await _mediator.Send(request, cancellationToken);
    }

    public async Task<RegisterAdminResponse> RegisterAdmin(RegisterAdminRequest request, CancellationToken cancellationToken)
    {
        return await _mediator.Send(request, cancellationToken);
    }

    public async Task<ChangePasswordResponse> ChangePassword(ChangePasswordRequest request, CancellationToken cancellationToken)
    {
        return await _mediator.Send(request, cancellationToken);
    }

    public async Task<ConfirmEmailResponse> ConfirmEmail(ConfirmEmailRequest request, CancellationToken cancellationToken)
    {
        return await _mediator.Send(request, cancellationToken);
    }

    public async Task<LoginResponse> Login(LoginRequest request, CancellationToken cancellationToken)
    {
        return await _mediator.Send(request, cancellationToken);
    }
}
