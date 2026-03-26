using EducationPlatform.Modules.Users.Application.Abstractions.Repositories;
using EducationPlatform.Modules.Users.Application.Abstractions.Security;
using EducationPlatform.Modules.Users.Application.Contracts.Auth;
using FluentValidation;

namespace EducationPlatform.Modules.Users.Application.Handlers.Auth;

public class LoginUserHandler
{
    private readonly IUsersRepository _repository;
    private readonly IValidator<LoginUserRequest> _validator;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtProvider _jwtProvider;

    public LoginUserHandler(
        IUsersRepository repository,
        IValidator<LoginUserRequest> validator,
        IPasswordHasher passwordHasher,
        IJwtProvider jwtProvider)
    {
        _repository = repository;
        _validator = validator;
        _passwordHasher = passwordHasher;
        _jwtProvider = jwtProvider;
    }

    public async Task<LoginResponse> HandleAsync(LoginUserRequest request, CancellationToken cancellationToken)
    {
        var validationResult = await _validator.ValidateAsync(request, cancellationToken);

        if (!validationResult.IsValid)
            throw new ValidationException(validationResult.Errors);

        var user = !request.UsernameOrEmail.Contains('@')
            ? throw new InvalidOperationException("Invalid username or email")
            : request.UsernameOrEmail[0] is '@'
                ? await _repository.GetByUserNameAsync(request.UsernameOrEmail, cancellationToken)
                  ?? throw new InvalidOperationException($"User with username '{request.UsernameOrEmail}' not found")
                : await _repository.GetByEmailAsync(request.UsernameOrEmail, cancellationToken)
                  ?? throw new InvalidOperationException($"User with email '{request.UsernameOrEmail}' not found");

        var checkPassword = _passwordHasher.Verify(request.Password, user.HashedPassword);

        if (!checkPassword)
            throw new InvalidOperationException("Invalid credentials");

        var jwtToken = _jwtProvider.GenerateJwt(user);

        return new LoginResponse(
            jwtToken,
            user.Email,
            user.UserName);
    }
}