using NevanaGear.Domain.Enums;

namespace NevanaGear.Application.DTOs.Reports;

public sealed class InventoryReportRow
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Brand { get; set; } = "";
    public string SerialNumber { get; set; } = "";
    public ToolStatus Status { get; set; }
    public string StorageLocationCode { get; set; } = "";
    public string? LastBorrowedByCollaboratorName { get; set; }
}

public sealed class MovementReportRow
{
    public int Id { get; set; }
    public int ToolId { get; set; }
    public string ToolName { get; set; } = "";
    public int CollaboratorId { get; set; }
    public string CollaboratorName { get; set; } = "";
    public ToolMovementType Type { get; set; }
    public DateTime OccurredAt { get; set; }
    public string? Notes { get; set; }
}

public sealed record ReportExportFile(string FileName, string ContentType, byte[] Content);
