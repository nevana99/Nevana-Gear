using NevanaGear.Domain.Entities;

namespace NevanaGear.Application.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByUsernameAsync(string username, CancellationToken cancellationToken);
    Task<int> CreateAsync(User user, CancellationToken cancellationToken);
    Task UpdatePasswordAsync(int userId, string passwordHash, CancellationToken cancellationToken);
}
