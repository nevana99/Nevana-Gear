using System.Text;
using Dapper;
using NevanaGear.Application.DTOs.Dashboard;
using NevanaGear.Application.DTOs.Reports;
using NevanaGear.Application.DTOs.Tools;
using NevanaGear.Application.Interfaces;
using NevanaGear.Domain.Entities;
using NevanaGear.Domain.Enums;
using NevanaGear.Infrastructure.Data;

namespace NevanaGear.Infrastructure.Repositories;

public sealed class ToolRepository(DbConnectionFactory connectionFactory) : IToolRepository
{
    public async Task<IReadOnlyList<ToolResponse>> SearchAsync(ToolFilter filter, CancellationToken cancellationToken)
    {
        var sql = new StringBuilder("""
            SELECT t.id Id, t.name Name, t.brand Brand, t.serial_number SerialNumber,
                   t.status Status, t.storage_location_id StorageLocationId,
                   sl.code StorageLocationCode,
                   t.last_borrowed_by_collaborator_id LastBorrowedByCollaboratorId,
                   c.full_name LastBorrowedByCollaboratorName
            FROM tools t
            INNER JOIN storage_locations sl ON sl.id = t.storage_location_id
            LEFT JOIN collaborators c ON c.id = t.last_borrowed_by_collaborator_id
            WHERE 1 = 1
            """);

        var parameters = new DynamicParameters();

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            sql.Append("\nAND (t.name LIKE @Search OR t.brand LIKE @Search OR t.serial_number LIKE @Search OR sl.code LIKE @Search)");
            parameters.Add("Search", $"%{filter.Search.Trim()}%");
        }

        if (filter.Status is not null)
        {
            sql.Append("\nAND t.status = @Status");
            parameters.Add("Status", filter.Status);
        }

        if (filter.StorageLocationId is not null)
        {
            sql.Append("\nAND t.storage_location_id = @StorageLocationId");
            parameters.Add("StorageLocationId", filter.StorageLocationId);
        }

        sql.Append("\nORDER BY t.name, t.serial_number;");

        using var connection = connectionFactory.CreateConnection();
        var rows = await connection.QueryAsync<ToolResponse>(new CommandDefinition(sql.ToString(), parameters, cancellationToken: cancellationToken));
        return rows.ToList();
    }

    public async Task<Tool?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        const string sql = """
            SELECT id Id, name Name, brand Brand, serial_number SerialNumber, status Status,
                   storage_location_id StorageLocationId,
                   last_borrowed_by_collaborator_id LastBorrowedByCollaboratorId,
                   created_at CreatedAt, updated_at UpdatedAt
            FROM tools
            WHERE id = @Id
            LIMIT 1;
            """;

        using var connection = connectionFactory.CreateConnection();
        return await connection.QuerySingleOrDefaultAsync<Tool>(new CommandDefinition(sql, new { Id = id }, cancellationToken: cancellationToken));
    }

    public async Task<Tool?> GetBySerialNumberAsync(string serialNumber, CancellationToken cancellationToken)
    {
        const string sql = """
            SELECT id Id, name Name, brand Brand, serial_number SerialNumber, status Status,
                   storage_location_id StorageLocationId,
                   last_borrowed_by_collaborator_id LastBorrowedByCollaboratorId,
                   created_at CreatedAt, updated_at UpdatedAt
            FROM tools
            WHERE serial_number = @SerialNumber
            LIMIT 1;
            """;

        using var connection = connectionFactory.CreateConnection();
        return await connection.QuerySingleOrDefaultAsync<Tool>(new CommandDefinition(sql, new { SerialNumber = serialNumber }, cancellationToken: cancellationToken));
    }

    public async Task<int> CreateAsync(Tool tool, CancellationToken cancellationToken)
    {
        const string sql = """
            INSERT INTO tools (name, brand, serial_number, status, storage_location_id, last_borrowed_by_collaborator_id, created_at)
            VALUES (@Name, @Brand, @SerialNumber, @Status, @StorageLocationId, @LastBorrowedByCollaboratorId, @CreatedAt);
            SELECT LAST_INSERT_ID();
            """;

        using var connection = connectionFactory.CreateConnection();
        return await connection.ExecuteScalarAsync<int>(new CommandDefinition(sql, tool, cancellationToken: cancellationToken));
    }

    public async Task UpdateAsync(Tool tool, CancellationToken cancellationToken)
    {
        const string sql = """
            UPDATE tools
            SET name = @Name, brand = @Brand, serial_number = @SerialNumber,
                status = @Status, storage_location_id = @StorageLocationId,
                last_borrowed_by_collaborator_id = @LastBorrowedByCollaboratorId,
                updated_at = @UpdatedAt
            WHERE id = @Id;
            """;

        using var connection = connectionFactory.CreateConnection();
        await connection.ExecuteAsync(new CommandDefinition(sql, tool, cancellationToken: cancellationToken));
    }

    public async Task UpdateStatusAsync(int id, ToolStatus status, int? lastBorrowedByCollaboratorId, CancellationToken cancellationToken)
    {
        const string sql = """
            UPDATE tools
            SET status = @Status,
                last_borrowed_by_collaborator_id = @LastBorrowedByCollaboratorId,
                updated_at = UTC_TIMESTAMP()
            WHERE id = @Id;
            """;

        using var connection = connectionFactory.CreateConnection();
        await connection.ExecuteAsync(new CommandDefinition(sql, new
        {
            Id = id,
            Status = status,
            LastBorrowedByCollaboratorId = lastBorrowedByCollaboratorId
        }, cancellationToken: cancellationToken));
    }

    public async Task<DashboardStatsResponse> GetDashboardStatsAsync(CancellationToken cancellationToken)
    {
        const string sql = """
            SELECT
                COALESCE(SUM(CASE WHEN status <> 4 THEN 1 ELSE 0 END), 0) TotalTools,
                COALESCE(SUM(CASE WHEN status = 1 THEN 1 ELSE 0 END), 0) AvailableTools,
                COALESCE(SUM(CASE WHEN status = 2 THEN 1 ELSE 0 END), 0) BorrowedTools,
                COALESCE(SUM(CASE WHEN status = 3 THEN 1 ELSE 0 END), 0) LostTools
            FROM tools;
            """;

        using var connection = connectionFactory.CreateConnection();
        var stats = await connection.QuerySingleAsync<DashboardStatsRow>(new CommandDefinition(sql, cancellationToken: cancellationToken));

        var lossRate = stats.TotalTools == 0
            ? 0
            : Math.Round((decimal)stats.LostTools / stats.TotalTools * 100, 2);

        return new DashboardStatsResponse(stats.TotalTools, stats.AvailableTools, stats.BorrowedTools, stats.LostTools, lossRate);
    }

    public async Task<IReadOnlyList<InventoryReportRow>> GetInventoryReportAsync(CancellationToken cancellationToken)
    {
        const string sql = """
            SELECT t.id Id, t.name Name, t.brand Brand, t.serial_number SerialNumber,
                   t.status Status, sl.code StorageLocationCode,
                   c.full_name LastBorrowedByCollaboratorName
            FROM tools t
            INNER JOIN storage_locations sl ON sl.id = t.storage_location_id
            LEFT JOIN collaborators c ON c.id = t.last_borrowed_by_collaborator_id
            WHERE t.status <> 4
            ORDER BY sl.code, t.name;
            """;

        using var connection = connectionFactory.CreateConnection();
        var rows = await connection.QueryAsync<InventoryReportRow>(new CommandDefinition(sql, cancellationToken: cancellationToken));
        return rows.ToList();
    }

    private sealed class DashboardStatsRow
    {
        public int TotalTools { get; set; }
        public int AvailableTools { get; set; }
        public int BorrowedTools { get; set; }
        public int LostTools { get; set; }
    }
}
