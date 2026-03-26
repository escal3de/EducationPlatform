using CSharpFunctionalExtensions;

namespace EducationPlatform.Modules.Courses.Domain;

public class Course
{
    public const int MIN_NAME_LENGTH = 10;
    public const int MAX_NAME_LENGTH = 108;

    public const int MIN_DESCRIPTION_LENGTH = 30;
    public const int MAX_DESCRIPTION_LENGTH = 512;

    public const int MIN_CONTENT_LENGTH = 10;
    public const int MAX_CONTENT_LENGTH = 8192;

    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public string Description { get; private set; }
    public string Content { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    private Course(string name, string description, string content)
    {
        Id = Guid.NewGuid();
        Name = name;
        Description = description;
        Content = content;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public static Result<Course> Create(string name, string description, string content)
    {
        var validate = Validate(name, description, content);
        if (validate.IsFailure)
            throw new InvalidOperationException(validate.Error);

        var course = new Course(name, description, content);
        
        return Result.Success(course);
    }

    private static Result Validate(string name, string description, string content)
    {
        if (string.IsNullOrWhiteSpace(name) || (name.Length > MAX_NAME_LENGTH || name.Length < MIN_NAME_LENGTH))
            return Result.Failure("Invalid name");

        if (string.IsNullOrWhiteSpace(description) || (description.Length > MAX_DESCRIPTION_LENGTH ||
                                                       description.Length < MIN_DESCRIPTION_LENGTH))
            return Result.Failure("Invalid description");

        if (string.IsNullOrWhiteSpace(content) ||
            (content.Length > MAX_CONTENT_LENGTH || content.Length < MIN_CONTENT_LENGTH))
            return Result.Failure("Invalid content");

        return Result.Success();
    }
}