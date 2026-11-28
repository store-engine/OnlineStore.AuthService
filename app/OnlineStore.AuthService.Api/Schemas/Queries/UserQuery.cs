using HotChocolate.Authorization;
using MediatR;
using OnlineStore.AuthService.Api.Constants;
using OnlineStore.AuthService.Core.Handlers.GetUsers;
using OnlineStore.CommonComponent.Constants;

namespace OnlineStore.AuthService.Api.Schemas.Queries;

[ExtendObjectType(ServiceConstants.CommonQueryType)]
public class UserQuery
{
    private readonly IMediator _mediator;

    public UserQuery(IMediator mediator)
    {
        _mediator = mediator;
    }

    [Authorize(Roles = new[] { UserRoles.Admin })]
    [UseServiceScope]
    [UseOffsetPaging(IncludeTotalCount = true, DefaultPageSize = 10)]
    public async Task<IQueryable<GetUserResponse>> GetUsers(CancellationToken cancellationToken)
    {
        return await _mediator.Send(new GetUsersRequest(), cancellationToken);
    }
}
