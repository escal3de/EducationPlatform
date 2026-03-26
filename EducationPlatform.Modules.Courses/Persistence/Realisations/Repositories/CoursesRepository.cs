using EducationPlatform.Modules.Courses.Application.Abstractions.Repositories;
using EducationPlatform.Modules.Courses.Domain;
using EducationPlatform.Modules.Courses.Persistence.DataBase;
using Microsoft.EntityFrameworkCore;

namespace EducationPlatform.Modules.Courses.Persistence.Realisations.Repositories;

public class CoursesRepository : ICoursesRepository
{
    private readonly CoursesDbContext _context;

    public CoursesRepository(CoursesDbContext context)
    {
        _context = context;
    }

    public async Task CreateAsync(Course course, CancellationToken cancellationToken)
    {
        await _context.Courses.AddAsync(course, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<Course?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        => await _context.Courses.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

    public async Task<IEnumerable<Course?>> GetAllAsync(CancellationToken cancellationToken)
        => await _context.Courses.ToListAsync(cancellationToken);

    public async Task DeleteAsync(Course course, CancellationToken cancellationToken)
    {
        _context.Courses.Remove(course);
        await _context.SaveChangesAsync(cancellationToken);
    }
}