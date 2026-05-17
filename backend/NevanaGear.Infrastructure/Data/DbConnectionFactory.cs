using System.Data;
using Microsoft.Extensions.Configuration;
using MySqlConnector;

namespace NevanaGear.Infrastructure.Data;

public sealed class DbConnectionFactory(IConfiguration configuration)
{
    public IDbConnection CreateConnection()
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("ConnectionStrings:DefaultConnection não foi configurada.");

        return new MySqlConnection(connectionString);
    }
}
