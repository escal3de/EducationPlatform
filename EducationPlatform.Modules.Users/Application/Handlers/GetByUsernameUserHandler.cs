using EducationPlatform.Modules.Users.Application.Abstractions.Repositories;
using EducationPlatform.Modules.Users.Application.Contracts;

namespace EducationPlatform.Modules.Users.Application.Handlers;

public class GetByUsernameUserHandler(IUsersRepository repository)
{
    private readonly IUsersRepository _repository = repository;

    public async Task<UserResponse> HandleAsync(string userName, CancellationToken cancellationToken)
    {
        var user = await _repository.GetByUserNameAsync(userName, cancellationToken);

        if (user is null)
            throw new InvalidOperationException($"User with username '{userName}' not found");

        return new UserResponse(user.Id, user.Name, user.UserName, user.Email, user.CreatedAt, user.UpdatedAt);
    }
}