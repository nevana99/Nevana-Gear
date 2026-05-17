using Dapper;
using NevanaGear.Application.Interfaces;
using NevanaGear.Domain.Entities;
using NevanaGear.Infrastructure.Data;

namespace NevanaGear.Infrastructure.Repositories;

public sealed class UserRepository(DbConnectionFactory connectionFactory) : IUserRepository
{
    public async Task<User?> GetByUsernameAsync(string username, CancellationToken cancellationToken)
    {
        const string sql = """
            SELECT id Id, name Name, username Username, password_hash PasswordHash,
                   secret_question_id SecretQuestionId, secret_answer_hash SecretAnswerHash,
                   created_at CreatedAt, updated_at UpdatedAt
            FROM users
            WHERE username = @Username
            LIMIT 1;
            """;

        using var connection = connectionFactory.CreateConnection();
        return await connection.QuerySingleOrDefaultAsync<User>(new CommandDefinition(sql, new { Username = username }, cancellationToken: cancellationToken));
    }

    public async Task<int> CreateAsync(User user, CancellationToken cancellationToken)
    {
        const string sql = """
            INSERT INTO users (name, username, password_hash, secret_question_id, secret_answer_hash, created_at)
            VALUES (@Name, @Username, @PasswordHash, @SecretQuestionId, @SecretAnswerHash, @CreatedAt);
            SELECT LAST_INSERT_ID();
            """;

        using var connection = connectionFactory.CreateConnection();
        return await connection.ExecuteScalarAsync<int>(new CommandDefinition(sql, user, cancellationToken: cancellationToken));
    }

    public async Task UpdatePasswordAsync(int userId, string passwordHash, CancellationToken cancellationToken)
    {
        const string sql = """
            UPDATE users
            SET password_hash = @PasswordHash, updated_at = UTC_TIMESTAMP()
            WHERE id = @UserId;
            """;

        using var connection = connectionFactory.CreateConnection();
        await connection.ExecuteAsync(new CommandDefinition(sql, new { UserId = userId, PasswordHash = passwordHash }, cancellationToken: cancellationToken));
    }
}
