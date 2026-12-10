using MyApplication.Infrastructure.Data.Interfaces;
using Npgsql;

namespace MyApplication.Infrastructure.Data.ConnectionFactory;

public sealed class NpgsqlConnectionFactory : IDbConnectionFactory
{
    private readonly string _connectionString;

    public NpgsqlConnectionFactory(string connectionString)
    {
        _connectionString = string.IsNullOrWhiteSpace(connectionString)
            ? throw new InvalidOperationException("Connection string 'Default' is not configured.")
            : connectionString;
    }

    public NpgsqlConnection CreateConnection() => new(_connectionString);
}
