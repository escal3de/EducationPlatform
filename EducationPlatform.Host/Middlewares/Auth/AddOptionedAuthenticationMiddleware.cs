using System.Text;
using EducationPlatform.Modules.Users.Infrastructure.Realisations.Security.Options;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

namespace EducationPlatform.Host.Middlewares.Auth;

public static class AddOptionedAuthenticationMiddleware
{
    public static IServiceCollection AddOptionedAuthentication(this IServiceCollection services,
        IConfiguration configuration)
    {
        var jwtOptions = configuration.GetRequiredSection("JwtOptions")
            .Get<JwtOptions>() ?? throw new InvalidOperationException($"JwtOptions is missing.");
        
        if (string.IsNullOrWhiteSpace(jwtOptions.SecretKey))
            throw new InvalidOperationException($"JwtOptions:SecretKey is missing.");
        
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters()
                {
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.SecretKey))
                };

                options.Events = new JwtBearerEvents()
                {
                    OnMessageReceived = context =>
                    {
                        var accessToken = context.Request.Cookies["accessToken"];

                        if (!string.IsNullOrWhiteSpace(accessToken))
                            context.Token = accessToken;
                        
                        return Task.CompletedTask;
                    }
                };
            });
        services.AddAuthorization();
        
        return services;
    }
}