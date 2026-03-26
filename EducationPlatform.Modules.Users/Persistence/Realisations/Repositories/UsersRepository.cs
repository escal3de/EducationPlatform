using EducationPlatform.Modules.Users.Application.Abstractions.Repositories;
using EducationPlatform.Modules.Users.Domain;
using EducationPlatform.Modules.Users.Persistence.DataBase;
using Microsoft.EntityFrameworkCore;

namespace EducationPlatform.Modules.Users.Persistence.Realisations.Repositories;

public class UsersRepository : IUsersRepository
{
    private readonly UsersDbContext _dbContext;

    public UsersRepository(UsersDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task CreateAsync(User user, CancellationToken cancellationToken)
    {
        await _dbContext.AddAsync(user, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        => await _dbContext.Users.FirstOrDefaultAsync(user => user.Id == id, cancellationToken);

    public async Task<User?> GetByUserNameAsync(string userName, CancellationToken cancellationToken)
        => await _dbContext.Users.FirstOrDefaultAsync(user => user.UserName == userName, cancellationToken);

    public async Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken)
        => await _dbContext.Users.FirstOrDefaultAsync(user => user.Email == email, cancellationToken);

    public async Task<IEnumerable<User?>> GetAllAsync(CancellationToken cancellationToken)
        => await _dbContext.Users.ToListAsync(cancellationToken);

    public async Task DeleteAsync(User user, CancellationToken cancellationToken)
    {
        _dbContext.Users.Remove(user);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}