using Npgsql;

namespace MyApplication.Infrastructure.Data.Interfaces;

public interface IDbConnectionFactory
{
    NpgsqlConnection CreateConnection();
}
