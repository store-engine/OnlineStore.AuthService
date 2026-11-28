using MediatR;
using System.ComponentModel.DataAnnotations;

namespace OnlineStore.AuthService.Core.Handlers.ChangePassword;

public class ChangePasswordRequest : IRequest<ChangePasswordResponse>
{
    [Required]
    public required string Username { get; set; }

    [Required]
    public required string OldPassword { get; set; }

    [Required]
    public required string NewPassword { get; set; }

    [Required]
    public required string ConfirmedNewPassword { get; set; }
}
