using NevanaGear.Domain.Enums;

namespace NevanaGear.Application.DTOs.Tools;

public sealed class ToolResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Brand { get; set; } = "";
    public string SerialNumber { get; set; } = "";
    public ToolStatus Status { get; set; }
    public int StorageLocationId { get; set; }
    public string StorageLocationCode { get; set; } = "";
    public int? LastBorrowedByCollaboratorId { get; set; }
    public string? LastBorrowedByCollaboratorName { get; set; }
}

public sealed record ToolFilter(string? Search, ToolStatus? Status, int? StorageLocationId);

public sealed record CreateToolRequest(
    string Name,
    string Brand,
    string SerialNumber,
    int StorageLocationId);

public sealed record UpdateToolRequest(
    string Name,
    string Brand,
    string SerialNumber,
    ToolStatus Status,
    int StorageLocationId);

public sealed record CheckoutToolRequest(int CollaboratorId, string? Notes);

public sealed record ReturnToolRequest(int CollaboratorId, string? Notes);

public sealed record MarkToolLostRequest(string? Notes);
