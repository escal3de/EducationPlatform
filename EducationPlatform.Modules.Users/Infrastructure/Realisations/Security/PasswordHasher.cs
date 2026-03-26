using EducationPlatform.Modules.Users.Application.Abstractions.Security;
using EducationPlatform.Modules.Users.Domain;
using Microsoft.AspNetCore.Identity;

namespace EducationPlatform.Modules.Users.Infrastructure.Realisations.Security;

public class PasswordHasher : IPasswordHasher
{
    private readonly PasswordHasher<User> _passwordHasher = new();

    public string Hash(string password)
    {
        return _passwordHasher.HashPassword(null!, password);
    }

    public bool Verify(string password, string hashedPassword)
    {
        var result = _passwordHasher.VerifyHashedPassword(null!, hashedPassword, password);

        return result is PasswordVerificationResult.Success or PasswordVerificationResult.SuccessRehashNeeded;
    }
}