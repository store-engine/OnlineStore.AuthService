using MediatR;

namespace OnlineStore.AuthService.Core.Handlers.RemoveManagerRoleFromUser;

public class RemoveManagerRoleFromUserRequest: IRequest<RemoveManagerRoleFromUserResponse>
{
    public required string Id { get; set; }
}