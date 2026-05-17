using Dapper;
using NevanaGear.Application.DTOs.Reports;
using NevanaGear.Application.Interfaces;
using NevanaGear.Domain.Entities;
using NevanaGear.Infrastructure.Data;

namespace NevanaGear.Infrastructure.Repositories;

public sealed class ToolMovementRepository(DbConnectionFactory connectionFactory) : IToolMovementRepository
{
    public async Task<int> CreateAsync(ToolMovement movement, CancellationToken cancellationToken)
    {
        const string sql = """
            INSERT INTO tool_movements (tool_id, collaborator_id, type, occurred_at, notes)
            VALUES (@ToolId, @CollaboratorId, @Type, @OccurredAt, @Notes);
            SELECT LAST_INSERT_ID();
            """;

        using var connection = connectionFactory.CreateConnection();
        return await connection.ExecuteScalarAsync<int>(new CommandDefinition(sql, movement, cancellationToken: cancellationToken));
    }

    public async Task<ToolMovement?> GetLastByToolIdAsync(int toolId, CancellationToken cancellationToken)
    {
        const string sql = """
            SELECT id Id, tool_id ToolId, collaborator_id CollaboratorId, type Type,
                   occurred_at OccurredAt, notes Notes
            FROM tool_movements
            WHERE tool_id = @ToolId
            ORDER BY occurred_at DESC, id DESC
            LIMIT 1;
            """;

        using var connection = connectionFactory.CreateConnection();
        return await connection.QuerySingleOrDefaultAsync<ToolMovement>(new CommandDefinition(sql, new { ToolId = toolId }, cancellationToken: cancellationToken));
    }

    public async Task<IReadOnlyList<MovementReportRow>> GetMovementReportAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken)
    {
        const string sql = """
            SELECT tm.id Id, tm.tool_id ToolId, t.name ToolName,
                   tm.collaborator_id CollaboratorId, c.full_name CollaboratorName,
                   tm.type Type, tm.occurred_at OccurredAt, tm.notes Notes
            FROM tool_movements tm
            INNER JOIN tools t ON t.id = tm.tool_id
            INNER JOIN collaborators c ON c.id = tm.collaborator_id
            WHERE tm.occurred_at >= @StartDate AND tm.occurred_at <= @EndDate
            ORDER BY tm.occurred_at DESC, tm.id DESC;
            """;

        using var connection = connectionFactory.CreateConnection();
        var rows = await connection.QueryAsync<MovementReportRow>(new CommandDefinition(sql, new
        {
            StartDate = startDate,
            EndDate = endDate
        }, cancellationToken: cancellationToken));

        return rows.ToList();
    }
}
