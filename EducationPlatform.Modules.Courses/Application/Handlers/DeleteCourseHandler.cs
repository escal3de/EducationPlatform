using EducationPlatform.Modules.Courses.Application.Abstractions.Repositories;

namespace EducationPlatform.Modules.Courses.Application.Handlers;

public class DeleteCourseHandler(ICoursesRepository repository)
{
    private readonly ICoursesRepository _repository = repository;

    public async Task HandleAsync(Guid id, CancellationToken cancellationToken)
    {
        var course = await _repository.GetByIdAsync(id, cancellationToken);

        if (course is null)
            throw new InvalidOperationException($"Course with id '{id}' not found");

        await _repository.DeleteAsync(course, cancellationToken);
    }
}