using EducationPlatform.Modules.Users.Application.Abstractions.Repositories;
using EducationPlatform.Modules.Users.Application.Contracts;

namespace EducationPlatform.Modules.Users.Application.Handlers;

public class GetByEmailUserHandler(IUsersRepository repository)
{
    private readonly IUsersRepository _repository = repository;
    
    public async Task<UserResponse> HandleAsync(string email, CancellationToken cancellationToken)
    {
        var user = await _repository.GetByEmailAsync(email, cancellationToken);

        if (user is null)
            throw new InvalidOperationException($"User with email '{email}' not found");

        return new UserResponse(user.Id, user.Name, user.UserName, user.Email, user.CreatedAt, user.UpdatedAt);
    }
}