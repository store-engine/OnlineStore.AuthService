using MediatR;
using System.ComponentModel.DataAnnotations;

namespace OnlineStore.AuthService.Core.Handlers.RegisterAdmin;

public class RegisterAdminRequest : IRequest<RegisterAdminResponse>
{
    [Required]
    public required string Username { get; set; }

    [Required]
    public required string Email { get; set; }

    [Required]
    public required string Password { get; set; }

    [Required]
    public required string ConfirmedPassword { get; set; }
}
