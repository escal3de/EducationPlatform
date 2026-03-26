namespace EducationPlatform.Modules.Users.Application.Contracts.Auth;

public record RegisterUserRequest( 
    string Name,
    string UserName,
    string Email,
    string Password);