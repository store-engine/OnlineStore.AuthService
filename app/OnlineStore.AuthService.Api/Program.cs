using FluentValidation.AspNetCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.FeatureManagement;
using OnlineStore.AuthService.Api.Constants;
using OnlineStore.AuthService.Api.Extentions;
using OnlineStore.AuthService.Core.Abstractions;
using OnlineStore.AuthService.Core.ServiceBusMessaging;
using OnlineStore.AuthService.Core.Services;
using OnlineStore.AuthService.DataAccess;

namespace OnlineStore.AuthService.Api;

public class Program
{
    public static void Main(string[] args)
    {
        var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";

        var builder = WebApplication.CreateBuilder(args); 
        builder.Services.AddFeatureManagement(builder.Configuration.GetSection("FeatureFlags"));

        builder.Services.AddCors(options =>
        {
            options.AddPolicy(name: MyAllowSpecificOrigins,
                              builder =>
                              {
                                  var origins = Environment.GetEnvironmentVariable("CORS_ORIGINS")?.Split(';');
                                  if (origins != null)
                                  {
                                      builder.WithOrigins(origins)
                                        //builder.WithOrigins("http://localhost:8080",
                                        //                    "http://host.docker.internal:8080")
                                        .AllowAnyHeader()
                                        .AllowAnyMethod();
                                  }
                                  else
                                  {
                                      builder.AllowAnyOrigin()
                                        .AllowAnyHeader()
                                        .AllowAnyMethod();
                                  }
                              });
        });

        builder.SetGraphQL();

        builder.SetAuthentication();
        builder.SetMediatR();
        builder.Services.AddFluentValidationAutoValidation();

        builder.SetDBConfigs();
        builder.Services.RegisterConsumerServices();
        builder.AddKafkaService();

        builder.Services.AddTransient<IEmailService, EmailService>();
        //builder.Services.AddTransient<IServiceBusTopicSender, ServiceBusTopicSender>();

        var app = builder.Build();

        if (app.Environment.IsDevelopment())
        {

        }

        app.UseCors(MyAllowSpecificOrigins);
        //app.UseHttpsRedirection();
        app.UseAuthentication();
        app.UseWebSockets();

        if (app.Environment.IsDevelopment())
        {
            app.MapGraphQL(ServiceConstants.GraphQLPath);
        }
        else
        {
            app.MapGraphQL("/");
        }
        //app.MapGraphQL("");

        using (var scope = app.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AuthenticationDbContext>();
            db.Database.Migrate();
        }

        app.Run();
    }
}
