using EducationPlatform.Modules.Courses.Application.Abstractions.Repositories;
using EducationPlatform.Modules.Courses.Persistence.DataBase;
using EducationPlatform.Modules.Courses.Persistence.Realisations.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EducationPlatform.Modules.Courses.Persistence.DI;

public static class Injection
{
    private const string ConnectionStringName = "CoursesDatabase";

    public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString(ConnectionStringName)
                               ?? throw new InvalidOperationException(
                                   $"Connection string '{ConnectionStringName}' is not configured.");

        services.AddDbContext<CoursesDbContext>(options => options.UseSqlite(connectionString));
        services.AddScoped<ICoursesRepository, CoursesRepository>();

        return services;
    }
}
