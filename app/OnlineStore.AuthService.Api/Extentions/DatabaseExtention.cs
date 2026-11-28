using Microsoft.EntityFrameworkCore;
using Microsoft.FeatureManagement;
using OnlineStore.AuthService.DataAccess;

namespace OnlineStore.AuthService.Api.Extentions;

public static class DatabaseExtention
{
    public static void SetDBConfigs(this WebApplicationBuilder builder)
    {
        var connString = Environment.GetEnvironmentVariable("ConnectionString");
        var connectionEnvVar = Environment.GetEnvironmentVariable("CONNECTION_STRING");

        if (string.IsNullOrEmpty(connString))
        {
            if (!string.IsNullOrEmpty(connectionEnvVar))
            {
                connString = connectionEnvVar;
            }
            else
            {
                connString = builder.Configuration.GetConnectionString("ConnectionString");
            }
        }

        builder.Services.AddDbContext<AuthenticationDbContext>(options =>
        {
            options.UseNpgsql(connString);
        });
    }
}