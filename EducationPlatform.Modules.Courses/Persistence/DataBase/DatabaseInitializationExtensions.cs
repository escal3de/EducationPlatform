using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace EducationPlatform.Modules.Courses.Persistence.DataBase;

public static class DatabaseInitializationExtensions
{
    public static async Task InitializeCoursesDatabaseAsync(
        this IServiceProvider serviceProvider,
        CancellationToken cancellationToken = default)
    {
        await using var scope = serviceProvider.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<CoursesDbContext>();

        await dbContext.Database.EnsureCreatedAsync(cancellationToken);
    }
}
