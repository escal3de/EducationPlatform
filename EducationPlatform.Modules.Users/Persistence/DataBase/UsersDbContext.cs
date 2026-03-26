using EducationPlatform.Modules.Users.Domain;
using Microsoft.EntityFrameworkCore;

namespace EducationPlatform.Modules.Users.Persistence.DataBase;

public sealed class UsersDbContext(DbContextOptions<UsersDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(UsersDbContext).Assembly);
    }
}
