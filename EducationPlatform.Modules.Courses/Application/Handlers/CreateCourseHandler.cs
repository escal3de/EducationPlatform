using EducationPlatform.Modules.Courses.Application.Abstractions.Repositories;
using EducationPlatform.Modules.Courses.Application.Contracts;
using EducationPlatform.Modules.Courses.Domain;
using FluentValidation;

namespace EducationPlatform.Modules.Courses.Application.Handlers;

public class CreateCourseHandler(ICoursesRepository repository, IValidator<CreateCourseRequest> validator)
{
    private readonly ICoursesRepository _repository = repository;
    private readonly IValidator<CreateCourseRequest> _validator = validator;

    public async Task HandleAsync(CreateCourseRequest request, CancellationToken cancellationToken)
    {
        var validationResult = await _validator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
            throw new ValidationException(validationResult.Errors);

        var course = Course.Create(request.Name, request.Description, request.Content);
        if (course.IsFailure)
            throw new InvalidOperationException(course.Error);

        var courseValue = course.Value;

        await _repository.CreateAsync(courseValue, cancellationToken);
    }
}