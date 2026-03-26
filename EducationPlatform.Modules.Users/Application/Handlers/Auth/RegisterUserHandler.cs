using EducationPlatform.Modules.Users.Application.Abstractions.Repositories;
using EducationPlatform.Modules.Users.Application.Abstractions.Security;
using EducationPlatform.Modules.Users.Application.Contracts;
using EducationPlatform.Modules.Users.Application.Contracts.Auth;
using EducationPlatform.Modules.Users.Domain;
using FluentValidation;

namespace EducationPlatform.Modules.Users.Application.Handlers.Auth;

public class RegisterUserHandler
{
    private readonly IUsersRepository _repository;
    private readonly IValidator<RegisterUserRequest> _validator;
    private readonly IPasswordHasher _passwordHasher;

    public RegisterUserHandler(
        IUsersRepository repository,
        IValidator<RegisterUserRequest> validator,
        IPasswordHasher passwordHasher)
    {
        _repository = repository;
        _validator = validator;
        _passwordHasher = passwordHasher;
    }

    public async Task<UserResponse> HandleAsync(RegisterUserRequest request, CancellationToken cancellationToken)
    {
        var validationResult = await _validator.ValidateAsync(request, cancellationToken);

        if (!validationResult.IsValid)
            throw new ValidationException(validationResult.Errors);

        var passwordHash = _passwordHasher.Hash(request.Password);

        var user = User.Create(request.Name, request.UserName, request.Email, passwordHash);

        if (user.IsFailure)
            throw new InvalidOperationException(user.Error);

        var userValue = user.Value;
        
        var users = await _repository.GetAllAsync(cancellationToken);

        if (users.Any(u => u.Email == request.Email) || users.Any(u => u.UserName == request.UserName))
            throw new InvalidOperationException("This user already exists");

        await _repository.CreateAsync(userValue, cancellationToken);

        return new UserResponse(
            userValue.Id,
            userValue.Name, 
            userValue.UserName, 
            userValue.Email, 
            userValue.CreatedAt,
            userValue.UpdatedAt);
    }
}