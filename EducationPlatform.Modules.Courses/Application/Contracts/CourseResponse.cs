namespace EducationPlatform.Modules.Courses.Application.Contracts;

public record CourseResponse(
    Guid Id,
    string Name,
    string Description,
    string Content,
    DateTime CreatedAt,
    DateTime UpdatedAt);