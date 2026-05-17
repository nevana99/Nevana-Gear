using NevanaGear.Application.DTOs.Reports;

namespace NevanaGear.Application.Interfaces;

public interface IReportExporter
{
    ReportExportFile ExportInventory(IReadOnlyList<InventoryReportRow> rows);
    ReportExportFile ExportMovements(IReadOnlyList<MovementReportRow> rows, DateTime startDate, DateTime endDate);
}
