using NevanaGear.Application.Common;
using NevanaGear.Application.DTOs.StorageLocations;
using NevanaGear.Application.Interfaces;
using NevanaGear.Domain.Entities;

namespace NevanaGear.Application.Services;

public sealed class StorageLocationService(IStorageLocationRepository locations)
{
    public async Task<IReadOnlyList<StorageLocationResponse>> GetAllAsync(CancellationToken cancellationToken)
    {
        var rows = await locations.GetAllAsync(cancellationToken);
        return rows.Select(ToResponse).ToList();
    }

    public async Task<Result<StorageLocationResponse>> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        var location = await locations.GetByIdAsync(id, cancellationToken);
        return location is null
            ? Result<StorageLocationResponse>.Failure("Endereço físico não encontrado.")
            : Result<StorageLocationResponse>.Success(ToResponse(location));
    }

    public async Task<Result<StorageLocationResponse>> CreateAsync(CreateStorageLocationRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Code))
        {
            return Result<StorageLocationResponse>.Failure("Informe o código do endereço físico.");
        }

        var code = request.Code.Trim().ToUpperInvariant();
        if (await locations.GetByCodeAsync(code, cancellationToken) is not null)
        {
            return Result<StorageLocationResponse>.Failure("Já existe um endereço físico com este código.");
        }

        var location = new StorageLocation
        {
            Code = code,
            Description = request.Description?.Trim(),
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        location.Id = await locations.CreateAsync(location, cancellationToken);
        return Result<StorageLocationResponse>.Success(ToResponse(location));
    }

    public async Task<Result> UpdateAsync(int id, UpdateStorageLocationRequest request, CancellationToken cancellationToken)
    {
        var location = await locations.GetByIdAsync(id, cancellationToken);
        if (location is null)
        {
            return Result.Failure("Endereço físico não encontrado.");
        }

        var code = request.Code.Trim().ToUpperInvariant();
        var locationWithCode = await locations.GetByCodeAsync(code, cancellationToken);
        if (locationWithCode is not null && locationWithCode.Id != id)
        {
            return Result.Failure("Já existe outro endereço físico com este código.");
        }

        location.Code = code;
        location.Description = request.Description?.Trim();
        location.IsActive = request.IsActive;
        location.UpdatedAt = DateTime.UtcNow;

        await locations.UpdateAsync(location, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        if (await locations.GetByIdAsync(id, cancellationToken) is null)
        {
            return Result.Failure("Endereço físico não encontrado.");
        }

        await locations.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    private static StorageLocationResponse ToResponse(StorageLocation location)
    {
        return new StorageLocationResponse(location.Id, location.Code, location.Description, location.IsActive);
    }
}
