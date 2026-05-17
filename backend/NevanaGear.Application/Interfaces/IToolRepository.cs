using NevanaGear.Application.DTOs.Dashboard;
using NevanaGear.Application.DTOs.Reports;
using NevanaGear.Application.DTOs.Tools;
using NevanaGear.Domain.Entities;
using NevanaGear.Domain.Enums;

namespace NevanaGear.Application.Interfaces;

public interface IToolRepository
{
    Task<IReadOnlyList<ToolResponse>> SearchAsync(ToolFilter filter, CancellationToken cancellationToken);
    Task<Tool?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<Tool?> GetBySerialNumberAsync(string serialNumber, CancellationToken cancellationToken);
    Task<int> CreateAsync(Tool tool, CancellationToken cancellationToken);
    Task UpdateAsync(Tool tool, CancellationToken cancellationToken);
    Task UpdateStatusAsync(int id, ToolStatus status, int? lastBorrowedByCollaboratorId, CancellationToken cancellationToken);
    Task<DashboardStatsResponse> GetDashboardStatsAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<InventoryReportRow>> GetInventoryReportAsync(CancellationToken cancellationToken);
}
