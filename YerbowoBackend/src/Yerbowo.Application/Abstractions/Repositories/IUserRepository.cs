using Yerbowo.Domain.ValueObjects;

namespace Yerbowo.Application.Abstractions.Repositories;

public interface IUserRepository : IDbEntityRepository<User>
{
    Task<User> GetActiveByEmailAsync(Email email);
    Task<User> GetByEmailAsync(Email email);
    Task<bool> ExistsByEmailAsync(Email email);
}