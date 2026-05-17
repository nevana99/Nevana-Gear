namespace NevanaGear.Application.DTOs.StorageLocations;

public sealed record StorageLocationResponse(int Id, string Code, string? Description, bool IsActive);

public sealed record CreateStorageLocationRequest(string Code, string? Description);

public sealed record UpdateStorageLocationRequest(string Code, string? Description, bool IsActive);
