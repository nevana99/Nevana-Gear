using NevanaGear.Application.DTOs.Reports;
using NevanaGear.Application.Interfaces;

namespace NevanaGear.Application.Services;

public sealed class ReportService(
    IToolRepository tools,
    IToolMovementRepository movements,
    IReportExporter exporter)
{
    public Task<IReadOnlyList<InventoryReportRow>> GetInventoryAsync(CancellationToken cancellationToken)
    {
        return tools.GetInventoryReportAsync(cancellationToken);
    }

    public Task<IReadOnlyList<MovementReportRow>> GetMovementsAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken)
    {
        return movements.GetMovementReportAsync(startDate, endDate, cancellationToken);
    }

    public async Task<ReportExportFile> ExportInventoryAsync(CancellationToken cancellationToken)
    {
        var rows = await GetInventoryAsync(cancellationToken);
        return exporter.ExportInventory(rows);
    }

    public async Task<ReportExportFile> ExportMovementsAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken)
    {
        var rows = await GetMovementsAsync(startDate, endDate, cancellationToken);
        return exporter.ExportMovements(rows, startDate, endDate);
    }
}
