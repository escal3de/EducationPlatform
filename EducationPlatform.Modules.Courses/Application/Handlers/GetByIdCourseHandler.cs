using EducationPlatform.Modules.Courses.Application.Abstractions.Repositories;
using EducationPlatform.Modules.Courses.Application.Contracts;

namespace EducationPlatform.Modules.Courses.Application.Handlers;

public class GetByIdCourseHandler(ICoursesRepository repository)
{
    private readonly ICoursesRepository _repository = repository;

    public async Task<CourseResponse> HandleAsync(Guid id, CancellationToken cancellationToken)
    {
        var course = await _repository.GetByIdAsync(id, cancellationToken);

        if (course is null)
            throw new InvalidOperationException($"Course with id '{id}' not found");

        return new CourseResponse(
            course.Id, 
            course.Name, 
            course.Description, 
            course.Content, 
            course.CreatedAt, 
            course.UpdatedAt);
    }
}