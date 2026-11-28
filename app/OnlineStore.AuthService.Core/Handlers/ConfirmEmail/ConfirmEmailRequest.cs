using MediatR;

namespace OnlineStore.AuthService.Core.Handlers.ConfirmEmail;

public class ConfirmEmailRequest : IRequest<ConfirmEmailResponse>
{
    public required string Email { get; set; }
    public required string ConfirmationToken { get; set; }
}
