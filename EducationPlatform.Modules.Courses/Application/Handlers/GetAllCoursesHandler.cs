using EducationPlatform.Modules.Courses.Application.Abstractions.Repositories;
using EducationPlatform.Modules.Courses.Application.Contracts;
using EducationPlatform.Modules.Courses.Domain;

namespace EducationPlatform.Modules.Courses.Application.Handlers;

public class GetAllCoursesHandler(ICoursesRepository repository)
{
    private readonly ICoursesRepository _repository = repository;

    public async Task<IEnumerable<CourseResponse>> HandleAsync(CancellationToken cancellationToken)
    {
        var courses = await _repository.GetAllAsync(cancellationToken);

        if (courses is null)
            throw new InvalidOperationException("Courses list is empty");

        return courses.Select(c =>
            new CourseResponse(c.Id, c.Name, c.Description, c.Content, c.CreatedAt, c.UpdatedAt));
    }
}