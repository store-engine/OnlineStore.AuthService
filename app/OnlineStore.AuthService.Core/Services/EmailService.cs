using OnlineStore.AuthService.Core.Abstractions;
using System.Net.Mail;
using System.Net;
using Microsoft.Extensions.Configuration;
using OnlineStore.AuthService.Models;
using Microsoft.Extensions.Logging;

namespace OnlineStore.AuthService.Core.Services;

public class EmailService : IEmailService
{
    private readonly IConfiguration _configuration;
    private ILogger<EmailService> _logger;

    public EmailService(IConfiguration configuration, ILogger<EmailService> logger)
    {
        _configuration = configuration;
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public bool SendEmail(AuthUser user, Guid confirmationToken)
    {
        _logger.LogInformation("Sending email to {Email} with confirmation token.", user.Email);
        var appAddress = Environment.GetEnvironmentVariable("APP_ADDRESS");
        try 
        {
            using (var client = new SmtpClient())
            {
                client.Host = _configuration["GmailClient:Host"];
                client.Port = int.Parse(_configuration["GmailClient:Port"]);
                client.DeliveryMethod = SmtpDeliveryMethod.Network;
                client.UseDefaultCredentials = false;
                client.EnableSsl = true;
                client.Credentials = new NetworkCredential(_configuration["GmailClient:Email"], _configuration["GmailClient:AppPassword"]);
                using (var message = new MailMessage(
                    from: new MailAddress(_configuration["GmailClient:Email"], "OnlineStore"),
                    to: new MailAddress(user.Email, user.UserName)
                    ))
                {
                    message.Subject = $"ConfirmationToken for {user.UserName}";
                    //message.Body = $"Click this link http://localhost:8080/account/activation/{user.Email} and past this token - `{confirmationToken}` to confirm your email.";
                    message.Body = $"Click this link {appAddress}/account/activation/{user.Email}/{confirmationToken} to confirm your email.";

                    client.Send(message);
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending email to {Email}", user.Email);
            _logger.LogError("GmailClient:Host = {Host}", _configuration["GmailClient:Host"]);
            throw;
        }
        

        return true;
    }
}
