using Dapper;
using NevanaGear.Application.Interfaces;
using NevanaGear.Domain.Entities;
using NevanaGear.Infrastructure.Data;

namespace NevanaGear.Infrastructure.Repositories;

public sealed class StorageLocationRepository(DbConnectionFactory connectionFactory) : IStorageLocationRepository
{
    public async Task<IReadOnlyList<StorageLocation>> GetAllAsync(CancellationToken cancellationToken)
    {
        const string sql = """
            SELECT id Id, code Code, description Description, is_active IsActive,
                   created_at CreatedAt, updated_at UpdatedAt
            FROM storage_locations
            ORDER BY code;
            """;

        using var connection = connectionFactory.CreateConnection();
        var rows = await connection.QueryAsync<StorageLocation>(new CommandDefinition(sql, cancellationToken: cancellationToken));
        return rows.ToList();
    }

    public async Task<StorageLocation?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        const string sql = """
            SELECT id Id, code Code, description Description, is_active IsActive,
                   created_at CreatedAt, updated_at UpdatedAt
            FROM storage_locations
            WHERE id = @Id
            LIMIT 1;
            """;

        using var connection = connectionFactory.CreateConnection();
        return await connection.QuerySingleOrDefaultAsync<StorageLocation>(new CommandDefinition(sql, new { Id = id }, cancellationToken: cancellationToken));
    }

    public async Task<StorageLocation?> GetByCodeAsync(string code, CancellationToken cancellationToken)
    {
        const string sql = """
            SELECT id Id, code Code, description Description, is_active IsActive,
                   created_at CreatedAt, updated_at UpdatedAt
            FROM storage_locations
            WHERE code = @Code
            LIMIT 1;
            """;

        using var connection = connectionFactory.CreateConnection();
        return await connection.QuerySingleOrDefaultAsync<StorageLocation>(new CommandDefinition(sql, new { Code = code }, cancellationToken: cancellationToken));
    }

    public async Task<int> CreateAsync(StorageLocation location, CancellationToken cancellationToken)
    {
        const string sql = """
            INSERT INTO storage_locations (code, description, is_active, created_at)
            VALUES (@Code, @Description, @IsActive, @CreatedAt);
            SELECT LAST_INSERT_ID();
            """;

        using var connection = connectionFactory.CreateConnection();
        return await connection.ExecuteScalarAsync<int>(new CommandDefinition(sql, location, cancellationToken: cancellationToken));
    }

    public async Task UpdateAsync(StorageLocation location, CancellationToken cancellationToken)
    {
        const string sql = """
            UPDATE storage_locations
            SET code = @Code, description = @Description, is_active = @IsActive, updated_at = @UpdatedAt
            WHERE id = @Id;
            """;

        using var connection = connectionFactory.CreateConnection();
        await connection.ExecuteAsync(new CommandDefinition(sql, location, cancellationToken: cancellationToken));
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        const string sql = """
            UPDATE storage_locations
            SET is_active = 0, updated_at = UTC_TIMESTAMP()
            WHERE id = @Id;
            """;

        using var connection = connectionFactory.CreateConnection();
        await connection.ExecuteAsync(new CommandDefinition(sql, new { Id = id }, cancellationToken: cancellationToken));
    }
}
