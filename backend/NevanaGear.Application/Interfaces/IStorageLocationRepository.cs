using NevanaGear.Domain.Entities;

namespace NevanaGear.Application.Interfaces;

public interface IStorageLocationRepository
{
    Task<IReadOnlyList<StorageLocation>> GetAllAsync(CancellationToken cancellationToken);
    Task<StorageLocation?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<StorageLocation?> GetByCodeAsync(string code, CancellationToken cancellationToken);
    Task<int> CreateAsync(StorageLocation location, CancellationToken cancellationToken);
    Task UpdateAsync(StorageLocation location, CancellationToken cancellationToken);
    Task DeleteAsync(int id, CancellationToken cancellationToken);
}
