using EducationPlatform.Modules.Courses.Domain;
using Microsoft.EntityFrameworkCore;

namespace EducationPlatform.Modules.Courses.Persistence.DataBase;

public sealed class CoursesDbContext(DbContextOptions<CoursesDbContext> options) : DbContext(options)
{
    public DbSet<Course> Courses => Set<Course>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CoursesDbContext).Assembly);
    }
}
