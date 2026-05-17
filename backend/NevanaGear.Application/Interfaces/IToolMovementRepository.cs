using NevanaGear.Application.DTOs.Reports;
using NevanaGear.Domain.Entities;

namespace NevanaGear.Application.Interfaces;

public interface IToolMovementRepository
{
    Task<int> CreateAsync(ToolMovement movement, CancellationToken cancellationToken);
    Task<ToolMovement?> GetLastByToolIdAsync(int toolId, CancellationToken cancellationToken);
    Task<IReadOnlyList<MovementReportRow>> GetMovementReportAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken);
}
