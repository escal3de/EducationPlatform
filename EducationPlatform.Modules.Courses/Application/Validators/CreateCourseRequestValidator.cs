using EducationPlatform.Modules.Courses.Application.Contracts;
using EducationPlatform.Modules.Courses.Domain;
using FluentValidation;

namespace EducationPlatform.Modules.Courses.Application.Validators;

public class CreateCourseRequestValidator : AbstractValidator<CreateCourseRequest>
{
    public CreateCourseRequestValidator()
    {
        RuleFor(request => request.Name)
            .NotEmpty()
            .Length(Course.MIN_NAME_LENGTH, Course.MAX_NAME_LENGTH);

        RuleFor(request => request.Description)
            .NotEmpty()
            .Length(Course.MIN_DESCRIPTION_LENGTH, Course.MAX_DESCRIPTION_LENGTH);

        RuleFor(request => request.Content)
            .NotEmpty()
            .Length(Course.MIN_CONTENT_LENGTH, Course.MAX_CONTENT_LENGTH);
    }
}