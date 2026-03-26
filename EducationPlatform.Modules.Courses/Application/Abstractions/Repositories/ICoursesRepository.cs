using EducationPlatform.Modules.Courses.Domain;

namespace EducationPlatform.Modules.Courses.Application.Abstractions.Repositories;

public interface ICoursesRepository
{
    Task CreateAsync(Course course, CancellationToken cancellationToken);
    Task<Course?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<IEnumerable<Course?>> GetAllAsync(CancellationToken cancellationToken);
    Task DeleteAsync(Course course, CancellationToken cancellationToken);
}