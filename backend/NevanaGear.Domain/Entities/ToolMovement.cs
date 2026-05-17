using NevanaGear.Domain.Enums;

namespace NevanaGear.Domain.Entities;

public sealed class ToolMovement
{
    public int Id { get; set; }
    public int ToolId { get; set; }
    public int CollaboratorId { get; set; }
    public ToolMovementType Type { get; set; }
    public DateTime OccurredAt { get; set; }
    public string? Notes { get; set; }
}
