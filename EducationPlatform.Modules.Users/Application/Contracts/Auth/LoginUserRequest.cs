namespace EducationPlatform.Modules.Users.Application.Contracts.Auth;

public record LoginUserRequest(
    string UsernameOrEmail,
    string Password);