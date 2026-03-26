using EducationPlatform.Modules.Users.Domain;

namespace EducationPlatform.Modules.Users.Application.Abstractions.Security;

public interface IJwtProvider
{
    string GenerateJwt(User user);
}