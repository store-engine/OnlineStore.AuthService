using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using OnlineStore.AuthService.Core.Exceptions;
using OnlineStore.AuthService.Core.Exceptions.Login;
using OnlineStore.AuthService.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace OnlineStore.AuthService.Core.Handlers.Login;

public class LoginHandler : IRequestHandler<LoginRequest, LoginResponse>
{
    private readonly UserManager<AuthUser>? _userManager; // Made nullable
    private readonly IConfiguration _configuration;
    private readonly IServiceProvider serviceProvider;

    public LoginHandler(
        IConfiguration configuration,
        IServiceProvider serviceProvider
        )
    {
        _configuration = configuration;
        this.serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));

        var serviceScope = this.serviceProvider.GetRequiredService<IServiceScopeFactory>()
                        .CreateScope();
        _userManager = serviceScope.ServiceProvider.GetService<UserManager<AuthUser>>(); // Possible null, handled later
    }

    public async Task<LoginResponse> Handle(LoginRequest request, CancellationToken cancellationToken)
    {
        var user = _userManager != null ? await _userManager.FindByEmailAsync(request.Email) : throw new LoginError("User manager is not initialized.");
        if (user == null)
        {
            throw new LoginError($"Email or password is not correct."); // Handle null
        }

        var checkPassword = await _userManager.CheckPasswordAsync(user, request.Password);
        if (!checkPassword)
        {
            throw new LoginError($"Email or password is not correct.");
        }

        if (!user.EmailConfirmed)
        {
            throw new EmailNotConfirmedError("Email is not confirmed.");
        }
        if (user.AccessFailedCount >= 5)
        {
            throw new AccountBlockedError("Account is blocked");
        }

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        if (today >= DateOnly.FromDateTime(user.PasswordExpiration))
        {
            throw new PasswordExpiredError("Password expired.");
        }

        if (await _userManager.CheckPasswordAsync(user, request.Password))
        {
            await _userManager.ResetAccessFailedCountAsync(user);
            return await GetAuthToken(user);
        }

        await _userManager.AccessFailedAsync(user); // Ensure user is not null
        throw new BaseErrorException("Unauthorized");
    }

    private async Task<LoginResponse> GetAuthToken(AuthUser user)
    {
        var userRoles = _userManager != null ? await _userManager.GetRolesAsync(user) : throw new LoginError("User manager is not initialized.");

        var authClaims = new List<Claim>
            {
                new Claim(ClaimTypes.Email, user.Email ?? throw new ArgumentNullException(nameof(user.Email))), // Handle null
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim("userId", user.Id.ToString())
            };

        foreach (var userRole in userRoles)
        {
            authClaims.Add(new Claim(ClaimTypes.Role, userRole));
        }

        var tokenId = GetTokenId(authClaims);

        return new LoginResponse(new JwtSecurityTokenHandler().WriteToken(tokenId), tokenId.ValidTo, userRoles);
    }

    private JwtSecurityToken GetTokenId(List<Claim> authClaims)
    {
        var secret = _configuration["JWT:Secret"] ?? throw new ArgumentNullException("JWT:Secret"); // Handle null

        var authSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));

        var tokenId = new JwtSecurityToken(
            issuer: _configuration["JWT:ValidIssuer"],
            audience: _configuration["JWT:ValidAudience"],
            expires: DateTime.Now.AddHours(3),
            claims: authClaims,
            signingCredentials: new SigningCredentials(authSigningKey, SecurityAlgorithms.HmacSha256)
            );

        return tokenId;
    }
}

