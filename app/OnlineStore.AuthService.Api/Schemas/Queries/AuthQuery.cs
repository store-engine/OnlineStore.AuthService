using MediatR;
using OnlineStore.AuthService.Api.Constants;
using OnlineStore.AuthService.Core.Handlers.Login;
using LoginRequest = OnlineStore.AuthService.Core.Handlers.Login.LoginRequest;

namespace OnlineStore.AuthService.Api.Schemas.Queries;

[ExtendObjectType(ServiceConstants.CommonQueryType)]
public class AuthQuery
{
    private readonly IMediator _mediator;

    public AuthQuery(IMediator mediator)
    {
        _mediator = mediator;
    }

    [System.Obsolete("This method is obsolete. Use Mutation instead.")]
    public async Task<LoginResponse> Login(LoginRequest request, CancellationToken cancellationToken)
    {
        return await _mediator.Send(request, cancellationToken);
    }
}