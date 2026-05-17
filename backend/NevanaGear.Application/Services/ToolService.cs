using NevanaGear.Application.Common;
using NevanaGear.Application.DTOs.Tools;
using NevanaGear.Application.Interfaces;
using NevanaGear.Domain.Entities;
using NevanaGear.Domain.Enums;

namespace NevanaGear.Application.Services;

public sealed class ToolService(
    IToolRepository tools,
    IStorageLocationRepository locations,
    ICollaboratorRepository collaborators,
    IToolMovementRepository movements)
{
    public Task<IReadOnlyList<ToolResponse>> SearchAsync(ToolFilter filter, CancellationToken cancellationToken)
    {
        return tools.SearchAsync(filter, cancellationToken);
    }

    public async Task<Result<ToolResponse>> CreateAsync(CreateToolRequest request, CancellationToken cancellationToken)
    {
        var validation = ValidateToolFields(request.Name, request.Brand, request.SerialNumber);
        if (!validation.IsSuccess)
        {
            return Result<ToolResponse>.Failure(validation.Error!);
        }

        var location = await locations.GetByIdAsync(request.StorageLocationId, cancellationToken);
        if (location is null || !location.IsActive)
        {
            return Result<ToolResponse>.Failure("Endereço físico inválido ou inativo.");
        }

        if (await tools.GetBySerialNumberAsync(request.SerialNumber.Trim(), cancellationToken) is not null)
        {
            return Result<ToolResponse>.Failure("Já existe uma ferramenta com este número de série.");
        }

        var tool = new Tool
        {
            Name = request.Name.Trim(),
            Brand = request.Brand.Trim(),
            SerialNumber = request.SerialNumber.Trim(),
            StorageLocationId = request.StorageLocationId,
            Status = ToolStatus.Available,
            CreatedAt = DateTime.UtcNow
        };

        tool.Id = await tools.CreateAsync(tool, cancellationToken);
        var created = await tools.SearchAsync(new ToolFilter(tool.SerialNumber, null, null), cancellationToken);
        return Result<ToolResponse>.Success(created.Single(row => row.Id == tool.Id));
    }

    public async Task<Result> UpdateAsync(int id, UpdateToolRequest request, CancellationToken cancellationToken)
    {
        var validation = ValidateToolFields(request.Name, request.Brand, request.SerialNumber);
        if (!validation.IsSuccess)
        {
            return validation;
        }

        var tool = await tools.GetByIdAsync(id, cancellationToken);
        if (tool is null)
        {
            return Result.Failure("Ferramenta não encontrada.");
        }

        var location = await locations.GetByIdAsync(request.StorageLocationId, cancellationToken);
        if (location is null || !location.IsActive)
        {
            return Result.Failure("Endereço físico inválido ou inativo.");
        }

        var toolWithSerial = await tools.GetBySerialNumberAsync(request.SerialNumber.Trim(), cancellationToken);
        if (toolWithSerial is not null && toolWithSerial.Id != id)
        {
            return Result.Failure("Já existe outra ferramenta com este número de série.");
        }

        tool.Name = request.Name.Trim();
        tool.Brand = request.Brand.Trim();
        tool.SerialNumber = request.SerialNumber.Trim();
        tool.StorageLocationId = request.StorageLocationId;
        tool.Status = request.Status;
        tool.UpdatedAt = DateTime.UtcNow;

        await tools.UpdateAsync(tool, cancellationToken);
        return Result.Success();
    }

    public async Task<Result> CheckoutAsync(int toolId, CheckoutToolRequest request, CancellationToken cancellationToken)
    {
        var tool = await tools.GetByIdAsync(toolId, cancellationToken);
        if (tool is null)
        {
            return Result.Failure("Ferramenta não encontrada.");
        }

        if (tool.Status != ToolStatus.Available)
        {
            return Result.Failure("A ferramenta precisa estar disponível para retirada.");
        }

        var collaborator = await collaborators.GetByIdAsync(request.CollaboratorId, cancellationToken);
        if (collaborator is null || collaborator.Status != CollaboratorStatus.Active)
        {
            return Result.Failure("Colaborador inválido ou inativo.");
        }

        await tools.UpdateStatusAsync(toolId, ToolStatus.Borrowed, collaborator.Id, cancellationToken);
        await movements.CreateAsync(new ToolMovement
        {
            ToolId = toolId,
            CollaboratorId = collaborator.Id,
            Type = ToolMovementType.Checkout,
            OccurredAt = DateTime.UtcNow,
            Notes = request.Notes?.Trim()
        }, cancellationToken);

        return Result.Success();
    }

    public async Task<Result> ReturnAsync(int toolId, ReturnToolRequest request, CancellationToken cancellationToken)
    {
        var tool = await tools.GetByIdAsync(toolId, cancellationToken);
        if (tool is null)
        {
            return Result.Failure("Ferramenta não encontrada.");
        }

        if (tool.Status != ToolStatus.Borrowed)
        {
            return Result.Failure("A ferramenta precisa estar emprestada para devolução.");
        }

        var collaborator = await collaborators.GetByIdAsync(request.CollaboratorId, cancellationToken);
        if (collaborator is null)
        {
            return Result.Failure("Colaborador não encontrado.");
        }

        await tools.UpdateStatusAsync(toolId, ToolStatus.Available, tool.LastBorrowedByCollaboratorId, cancellationToken);
        await movements.CreateAsync(new ToolMovement
        {
            ToolId = toolId,
            CollaboratorId = collaborator.Id,
            Type = ToolMovementType.Return,
            OccurredAt = DateTime.UtcNow,
            Notes = request.Notes?.Trim()
        }, cancellationToken);

        return Result.Success();
    }

    public async Task<Result> MarkLostAsync(int toolId, MarkToolLostRequest request, CancellationToken cancellationToken)
    {
        var tool = await tools.GetByIdAsync(toolId, cancellationToken);
        if (tool is null)
        {
            return Result.Failure("Ferramenta não encontrada.");
        }

        if (tool.Status == ToolStatus.Lost)
        {
            return Result.Failure("A ferramenta já está registrada como perdida.");
        }

        var responsibleId = tool.LastBorrowedByCollaboratorId;
        if (responsibleId is null)
        {
            var lastMovement = await movements.GetLastByToolIdAsync(toolId, cancellationToken);
            responsibleId = lastMovement?.CollaboratorId;
        }

        if (responsibleId is null)
        {
            return Result.Failure("Não há último responsável registrado para esta ferramenta.");
        }

        await tools.UpdateStatusAsync(toolId, ToolStatus.Lost, responsibleId, cancellationToken);
        await movements.CreateAsync(new ToolMovement
        {
            ToolId = toolId,
            CollaboratorId = responsibleId.Value,
            Type = ToolMovementType.Lost,
            OccurredAt = DateTime.UtcNow,
            Notes = request.Notes?.Trim()
        }, cancellationToken);

        return Result.Success();
    }

    public async Task<Result> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var tool = await tools.GetByIdAsync(id, cancellationToken);
        if (tool is null)
        {
            return Result.Failure("Ferramenta não encontrada.");
        }

        tool.Status = ToolStatus.Inactive;
        tool.UpdatedAt = DateTime.UtcNow;
        await tools.UpdateAsync(tool, cancellationToken);
        return Result.Success();
    }

    private static Result ValidateToolFields(string name, string brand, string serialNumber)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return Result.Failure("Informe o nome da ferramenta.");
        }

        if (string.IsNullOrWhiteSpace(brand))
        {
            return Result.Failure("Informe a marca.");
        }

        if (string.IsNullOrWhiteSpace(serialNumber))
        {
            return Result.Failure("Informe o número de série.");
        }

        return Result.Success();
    }
}
