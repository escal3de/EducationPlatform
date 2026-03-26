using EducationPlatform.Modules.Courses.Application.Contracts;
using EducationPlatform.Modules.Courses.Application.DI;
using EducationPlatform.Modules.Courses.Application.Handlers;
using EducationPlatform.Modules.Courses.Persistence.DI;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EducationPlatform.Modules.Courses.API.Map;

public static class ModuleExtension
{
    public static IServiceCollection AddModuleCourses(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddApplication();
        services.AddPersistence(configuration);

        return services;
    }

    public static IEndpointRouteBuilder MapModuleCourses(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/courses")
            .RequireAuthorization();

        group.MapPost("/",
            async (CreateCourseHandler handler, CreateCourseRequest request,
                CancellationToken cancellationToken = default) =>
            {
                await handler.HandleAsync(request, cancellationToken);
                return Results.Created();
            });

        group.MapGet("/", async (GetAllCoursesHandler handler, CancellationToken cancellationToken = default)
            => Results.Ok(await handler.HandleAsync(cancellationToken)));

        group.MapGet("/{id:guid}",
            async (GetByIdCourseHandler handler, Guid id, CancellationToken cancellationToken = default)
                => Results.Ok(await handler.HandleAsync(id, cancellationToken)));

        group.MapDelete("/{id:guid}",
            async (DeleteCourseHandler handler, Guid id, CancellationToken cancellationToken = default) =>
            {
                await handler.HandleAsync(id, cancellationToken);
                return Results.NoContent();
            });

        return group;
    }
}