using EducationPlatform.Modules.Users.Application.Abstractions.Repositories;

namespace EducationPlatform.Modules.Users.Application.Handlers;

public class DeleteUserHandler(IUsersRepository repository)
{
    private readonly IUsersRepository _repository =  repository;

    public async Task HandleAsync(Guid id, CancellationToken cancellationToken)
    {
        var user = await _repository.GetByIdAsync(id, cancellationToken);
        
        if (user is null)
            throw new InvalidOperationException($"User with id {id} not found");
        
        await _repository.DeleteAsync(user, cancellationToken);
    }
}