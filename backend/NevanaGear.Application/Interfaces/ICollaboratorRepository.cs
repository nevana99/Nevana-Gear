using NevanaGear.Domain.Entities;

namespace NevanaGear.Application.Interfaces;

public interface ICollaboratorRepository
{
    Task<IReadOnlyList<Collaborator>> GetAllAsync(CancellationToken cancellationToken);
    Task<Collaborator?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<int> CreateAsync(Collaborator collaborator, CancellationToken cancellationToken);
    Task UpdateAsync(Collaborator collaborator, CancellationToken cancellationToken);
    Task DeleteAsync(int id, CancellationToken cancellationToken);
}
