using MediatR;

namespace OnlineStore.AuthService.Core.Handlers.AddManagerRoleToUser;

public class AddManagerRoleToUserRequest: IRequest<AddManagerRoleToUserResponse>
{
    public required string Id { get; set; }
}