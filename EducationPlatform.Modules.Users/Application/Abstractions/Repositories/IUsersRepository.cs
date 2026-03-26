using EducationPlatform.Modules.Users.Domain;

namespace EducationPlatform.Modules.Users.Application.Abstractions.Repositories;

public interface IUsersRepository
{
    Task CreateAsync(User user, CancellationToken cancellationToken);
    Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<User?> GetByUserNameAsync(string userName, CancellationToken cancellationToken);
    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken);
    Task<IEnumerable<User?>> GetAllAsync(CancellationToken cancellationToken);
    Task DeleteAsync(User user, CancellationToken cancellationToken);
}