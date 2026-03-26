using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace EducationPlatform.Modules.Users.Persistence.DataBase;

public static class DatabaseInitializationExtensions
{
    public static async Task InitializeUsersDatabaseAsync(
        this IServiceProvider serviceProvider,
        CancellationToken cancellationToken = default)
    {
        await using var scope = serviceProvider.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<UsersDbContext>();

        await dbContext.Database.EnsureCreatedAsync(cancellationToken);
    }
}
