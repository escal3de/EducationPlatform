using EducationPlatform.Modules.Users.Application.Abstractions.Repositories;
using EducationPlatform.Modules.Users.Application.Contracts;

namespace EducationPlatform.Modules.Users.Application.Handlers;

public class GetByIdUserHandler(IUsersRepository repository)
{
    private readonly IUsersRepository _repository = repository;

    public async Task<UserResponse> HandleAsync(Guid id, CancellationToken cancellationToken)
    {
        var user = await _repository.GetByIdAsync(id, cancellationToken);

        if (user is null)
            throw new InvalidOperationException($"User with id '{id}' not found");

        return new UserResponse(user.Id, user.Name, user.UserName, user.Email, user.CreatedAt, user.UpdatedAt);
    }
}