using NevanaGear.Application.Common;
using NevanaGear.Application.DTOs.Collaborators;
using NevanaGear.Application.Interfaces;
using NevanaGear.Domain.Entities;
using NevanaGear.Domain.Enums;

namespace NevanaGear.Application.Services;

public sealed class CollaboratorService(ICollaboratorRepository collaborators)
{
    public async Task<IReadOnlyList<CollaboratorResponse>> GetAllAsync(CancellationToken cancellationToken)
    {
        var rows = await collaborators.GetAllAsync(cancellationToken);
        return rows.Select(ToResponse).ToList();
    }

    public async Task<Result<CollaboratorResponse>> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        var collaborator = await collaborators.GetByIdAsync(id, cancellationToken);
        return collaborator is null
            ? Result<CollaboratorResponse>.Failure("Colaborador não encontrado.")
            : Result<CollaboratorResponse>.Success(ToResponse(collaborator));
    }

    public async Task<Result<CollaboratorResponse>> CreateAsync(CreateCollaboratorRequest request, CancellationToken cancellationToken)
    {
        var validation = Validate(request.FullName, request.Role, request.Department);
        if (!validation.IsSuccess)
        {
            return Result<CollaboratorResponse>.Failure(validation.Error!);
        }

        var collaborator = new Collaborator
        {
            FullName = request.FullName.Trim(),
            Role = request.Role.Trim(),
            Department = request.Department.Trim(),
            Status = CollaboratorStatus.Active,
            CreatedAt = DateTime.UtcNow
        };

        collaborator.Id = await collaborators.CreateAsync(collaborator, cancellationToken);
        return Result<CollaboratorResponse>.Success(ToResponse(collaborator));
    }

    public async Task<Result> UpdateAsync(int id, UpdateCollaboratorRequest request, CancellationToken cancellationToken)
    {
        var validation = Validate(request.FullName, request.Role, request.Department);
        if (!validation.IsSuccess)
        {
            return validation;
        }

        var collaborator = await collaborators.GetByIdAsync(id, cancellationToken);
        if (collaborator is null)
        {
            return Result.Failure("Colaborador não encontrado.");
        }

        collaborator.FullName = request.FullName.Trim();
        collaborator.Role = request.Role.Trim();
        collaborator.Department = request.Department.Trim();
        collaborator.Status = request.Status;
        collaborator.UpdatedAt = DateTime.UtcNow;

        await collaborators.UpdateAsync(collaborator, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        if (await collaborators.GetByIdAsync(id, cancellationToken) is null)
        {
            return Result.Failure("Colaborador não encontrado.");
        }

        await collaborators.DeleteAsync(id, cancellationToken);
        return Result.Success();
    }

    private static Result Validate(string fullName, string role, string department)
    {
        if (string.IsNullOrWhiteSpace(fullName))
        {
            return Result.Failure("Informe o nome completo.");
        }

        if (string.IsNullOrWhiteSpace(role))
        {
            return Result.Failure("Informe o cargo.");
        }

        if (string.IsNullOrWhiteSpace(department))
        {
            return Result.Failure("Informe o setor.");
        }

        return Result.Success();
    }

    private static CollaboratorResponse ToResponse(Collaborator collaborator)
    {
        return new CollaboratorResponse(
            collaborator.Id,
            collaborator.FullName,
            collaborator.Role,
            collaborator.Department,
            collaborator.Status);
    }
}
