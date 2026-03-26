using CSharpFunctionalExtensions;

namespace EducationPlatform.Modules.Users.Domain;

public class User
{
    public const int MIN_NAME_LENGTH = 3;
    public const int MAX_NAME_LENGTH = 64;

    public const int MIN_EMAIL_LENGTH = 8;
    public const int MAX_EMAIL_LENGTH = 72;
    
    public const int MIN_PASSWORD_LENGTH = 8;
    public const int MAX_PASSWORD_LENGTH = 128;

    public const int MIN_HASH_LENGTH = 8;

    public const int MIN_USERNAME_LENGTH = 4;
    public const int MAX_USERNAME_LENGTH = 18;

    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public string UserName { get; private set; }
    public string Email { get; private set; }
    public string HashedPassword { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    private User(string name, string userName, string email, string hashedPassword)
    {
        Id = Guid.NewGuid();
        Name = name;
        UserName = userName;
        Email = email;
        HashedPassword = hashedPassword;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public static Result<User> Create(string name, string userName, string email, string hashedPassword)
    {
        var validation = Validate(name, userName, email, hashedPassword);
        if (validation.IsFailure)
            return Result.Failure<User>(validation.Error);

        var user = new User(name, userName, email, hashedPassword);
        
        return Result.Success(user);
    }

    private static Result Validate(string name, string userName, string email, string hashedPassword)
    {
        if (string.IsNullOrWhiteSpace(name) || (name.Length > MAX_NAME_LENGTH || name.Length < MIN_NAME_LENGTH))
            return Result.Failure("Invalid name");

        if (string.IsNullOrWhiteSpace(userName) ||
            (userName.Length > MAX_USERNAME_LENGTH || userName.Length < MIN_USERNAME_LENGTH) ||
            userName[0] != '@')
            return Result.Failure("Invalid username");

        if (string.IsNullOrWhiteSpace(email) || (email.Length > MAX_EMAIL_LENGTH || email.Length < MIN_EMAIL_LENGTH))
            return Result.Failure("Invalid email");

        if (string.IsNullOrWhiteSpace(hashedPassword) || hashedPassword.Length < MIN_HASH_LENGTH)
            return Result.Failure("Invalid password");
        
        return Result.Success();
    }
}