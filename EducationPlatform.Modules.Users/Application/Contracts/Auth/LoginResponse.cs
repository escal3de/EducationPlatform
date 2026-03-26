namespace EducationPlatform.Modules.Users.Application.Contracts.Auth;

public record LoginResponse(
    string Token,
    string Email,
    string UserName);