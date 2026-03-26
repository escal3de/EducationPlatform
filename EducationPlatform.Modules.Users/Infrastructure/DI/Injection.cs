using EducationPlatform.Modules.Users.Application.Abstractions.Security;
using EducationPlatform.Modules.Users.Infrastructure.Realisations.Security;
using EducationPlatform.Modules.Users.Infrastructure.Realisations.Security.Options;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EducationPlatform.Modules.Users.Infrastructure.DI;

public static class Injection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IPasswordHasher, PasswordHasher>();
        services.AddScoped<IJwtProvider, JwtProvider>();
        
        services.Configure<JwtOptions>(configuration.GetRequiredSection("JwtOptions"));

        return services;
    }
}