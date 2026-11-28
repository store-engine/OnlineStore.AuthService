using MediatR;

namespace OnlineStore.AuthService.Core.Handlers.GetUsers;

public class GetUsersRequest: IRequest<IQueryable<GetUserResponse>>
{
}