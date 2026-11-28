using HotChocolate.Authorization;
using MediatR;
using OnlineStore.AuthService.Api.Constants;
using OnlineStore.AuthService.Core.Handlers.AddManagerRoleToUser;
using OnlineStore.AuthService.Core.Handlers.RemoveManagerRoleFromUser;
using OnlineStore.CommonComponent.Constants;

namespace OnlineStore.AuthService.Api.Schemas.Mutations;

[ExtendObjectType(ServiceConstants.CommonMutationType)]
public class UserMutation
{
    private readonly IMediator _mediator;

    public UserMutation(IMediator mediator)
    {
        _mediator = mediator;
    }

    [Authorize(Roles = new[] { UserRoles.Admin })]
    public async Task<AddManagerRoleToUserResponse> AddManagerRoleToUser(
                      AddManagerRoleToUserRequest request,
                             CancellationToken cancellationToken)
    {
        return await _mediator.Send(request, cancellationToken);
    }

    [Authorize(Roles = new[] { UserRoles.Admin })]
    public async Task<RemoveManagerRoleFromUserResponse> RemoveManagerRoleFromUser(
                             RemoveManagerRoleFromUserRequest request,
                                                         CancellationToken cancellationToken)
    {
        return await _mediator.Send(request, cancellationToken);
    }
}
