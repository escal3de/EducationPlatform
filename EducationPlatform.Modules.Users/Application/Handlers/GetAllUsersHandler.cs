using EducationPlatform.Modules.Users.Application.Abstractions.Repositories;
using EducationPlatform.Modules.Users.Application.Contracts;
using EducationPlatform.Modules.Users.Domain;

namespace EducationPlatform.Modules.Users.Application.Handlers;

public class GetAllUsersHandler(IUsersRepository repository)
{
    private readonly IUsersRepository _repository = repository;

    public async Task<IEnumerable<UserResponse>> HandleAsync(CancellationToken cancellationToken)
    {
        var users = await _repository.GetAllAsync(cancellationToken);

        if (users is null)
            throw new InvalidOperationException("Users list is empty");

        return users.Select(u => 
            new UserResponse(u.Id, u.Name, u.UserName, u.Email, u.CreatedAt, u.UpdatedAt));
    }
}