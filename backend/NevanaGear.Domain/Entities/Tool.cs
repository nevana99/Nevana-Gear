using NevanaGear.Domain.Enums;

namespace NevanaGear.Domain.Entities;

public sealed class Tool
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Brand { get; set; } = string.Empty;
    public string SerialNumber { get; set; } = string.Empty;
    public ToolStatus Status { get; set; }
    public int StorageLocationId { get; set; }
    public int? LastBorrowedByCollaboratorId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
