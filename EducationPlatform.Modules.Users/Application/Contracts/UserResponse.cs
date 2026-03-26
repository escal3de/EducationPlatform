namespace EducationPlatform.Modules.Users.Application.Contracts;

public record UserResponse(
    Guid Id,
    string Name,
    string UserName,
    string Email,
    DateTime CreatedAt,
    DateTime UpdatedAt);