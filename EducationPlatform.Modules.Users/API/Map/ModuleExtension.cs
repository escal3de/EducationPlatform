using EducationPlatform.Modules.Users.API.Map.Endpoints;
using EducationPlatform.Modules.Users.Application.DI;
using EducationPlatform.Modules.Users.Infrastructure.DI;
using EducationPlatform.Modules.Users.Persistence.DI;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EducationPlatform.Modules.Users.API.Map;

public static class ModuleExtension
{
    public static IServiceCollection AddModuleUsers(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddApplication();
        services.AddPersistence(configuration);
        services.AddInfrastructure(configuration);

        return services;
    }

    public static IEndpointRouteBuilder MapModuleUsers(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/users");

        group.MapAuthenticationEndpoint();
        group.MapActionsOfUsersEndpoint();

        return group;
    }
}