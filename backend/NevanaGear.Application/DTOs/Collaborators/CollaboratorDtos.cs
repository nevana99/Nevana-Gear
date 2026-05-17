using NevanaGear.Domain.Enums;

namespace NevanaGear.Application.DTOs.Collaborators;

public sealed record CollaboratorResponse(
    int Id,
    string FullName,
    string Role,
    string Department,
    CollaboratorStatus Status);

public sealed record CreateCollaboratorRequest(string FullName, string Role, string Department);

public sealed record UpdateCollaboratorRequest(
    string FullName,
    string Role,
    string Department,
    CollaboratorStatus Status);
