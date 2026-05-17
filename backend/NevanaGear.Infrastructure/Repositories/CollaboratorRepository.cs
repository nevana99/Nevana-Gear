using Dapper;
using NevanaGear.Application.Interfaces;
using NevanaGear.Domain.Entities;
using NevanaGear.Domain.Enums;
using NevanaGear.Infrastructure.Data;

namespace NevanaGear.Infrastructure.Repositories;

public sealed class CollaboratorRepository(DbConnectionFactory connectionFactory) : ICollaboratorRepository
{
    public async Task<IReadOnlyList<Collaborator>> GetAllAsync(CancellationToken cancellationToken)
    {
        const string sql = """
            SELECT id Id, full_name FullName, role Role, department Department, status Status,
                   created_at CreatedAt, updated_at UpdatedAt
            FROM collaborators
            ORDER BY full_name;
            """;

        using var connection = connectionFactory.CreateConnection();
        var rows = await connection.QueryAsync<Collaborator>(new CommandDefinition(sql, cancellationToken: cancellationToken));
        return rows.ToList();
    }

    public async Task<Collaborator?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        const string sql = """
            SELECT id Id, full_name FullName, role Role, department Department, status Status,
                   created_at CreatedAt, updated_at UpdatedAt
            FROM collaborators
            WHERE id = @Id
            LIMIT 1;
            """;

        using var connection = connectionFactory.CreateConnection();
        return await connection.QuerySingleOrDefaultAsync<Collaborator>(new CommandDefinition(sql, new { Id = id }, cancellationToken: cancellationToken));
    }

    public async Task<int> CreateAsync(Collaborator collaborator, CancellationToken cancellationToken)
    {
        const string sql = """
            INSERT INTO collaborators (full_name, role, department, status, created_at)
            VALUES (@FullName, @Role, @Department, @Status, @CreatedAt);
            SELECT LAST_INSERT_ID();
            """;

        using var connection = connectionFactory.CreateConnection();
        return await connection.ExecuteScalarAsync<int>(new CommandDefinition(sql, collaborator, cancellationToken: cancellationToken));
    }

    public async Task UpdateAsync(Collaborator collaborator, CancellationToken cancellationToken)
    {
        const string sql = """
            UPDATE collaborators
            SET full_name = @FullName, role = @Role, department = @Department,
                status = @Status, updated_at = @UpdatedAt
            WHERE id = @Id;
            """;

        using var connection = connectionFactory.CreateConnection();
        await connection.ExecuteAsync(new CommandDefinition(sql, collaborator, cancellationToken: cancellationToken));
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        const string sql = """
            UPDATE collaborators
            SET status = @Status, updated_at = UTC_TIMESTAMP()
            WHERE id = @Id;
            """;

        using var connection = connectionFactory.CreateConnection();
        await connection.ExecuteAsync(new CommandDefinition(sql, new { Id = id, Status = CollaboratorStatus.Inactive }, cancellationToken: cancellationToken));
    }
}
