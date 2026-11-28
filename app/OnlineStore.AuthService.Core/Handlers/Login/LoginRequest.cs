using MediatR;

namespace OnlineStore.AuthService.Core.Handlers.Login;

public class LoginRequest : IRequest<LoginResponse>
{
    public required string Email { get; set; }

    public required string Password { get; set; }
}
