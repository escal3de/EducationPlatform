namespace EducationPlatform.Modules.Courses.Application.Contracts;

public record CreateCourseRequest(
    string Name,
    string Description,
    string Content);