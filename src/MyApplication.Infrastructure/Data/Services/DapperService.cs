using System.Data;
using Dapper;
using Microsoft.Extensions.Logging;
using MyApplication.Infrastructure.Data.Interfaces;
using Npgsql;

namespace MyApplication.Infrastructure.Data.Services;

public sealed class DapperService(IDbConnectionFactory connectionFactory, ILogger<DapperService> logger) : IDapperService
{
    public async Task<IReadOnlyList<T>> QueryAsync<T>(string sql, object? parameters = null, CancellationToken cancellationToken = default) =>
        await WithConnectionAsync(async connection => (await connection.QueryAsync<T>(Command(sql, parameters, cancellationToken))).AsList(), cancellationToken);

    public Task<T?> QueryFirstOrDefaultAsync<T>(string sql, object? parameters = null, CancellationToken cancellationToken = default) =>
        WithConnectionAsync(connection => connection.QueryFirstOrDefaultAsync<T>(Command(sql, parameters, cancellationToken)), cancellationToken);

    public Task<T> QuerySingleAsync<T>(string sql, object? parameters = null, CancellationToken cancellationToken = default) =>
        WithConnectionAsync(connection => connection.QuerySingleAsync<T>(Command(sql, parameters, cancellationToken)), cancellationToken);

    public Task<int> ExecuteAsync(string sql, object? parameters = null, CancellationToken cancellationToken = default) =>
        WithConnectionAsync(connection => connection.ExecuteAsync(Command(sql, parameters, cancellationToken)), cancellationToken);

    public Task<T?> ExecuteScalarAsync<T>(string sql, object? parameters = null, CancellationToken cancellationToken = default) =>
        WithConnectionAsync(connection => connection.ExecuteScalarAsync<T>(Command(sql, parameters, cancellationToken)), cancellationToken);

    public async Task<(IReadOnlyList<TFirst> First, IReadOnlyList<TSecond> Second)> QueryMultipleAsync<TFirst, TSecond>(string sql, object? parameters = null, CancellationToken cancellationToken = default)
    {
        return await WithConnectionAsync(async connection =>
        {
            using var grid = await connection.QueryMultipleAsync(Command(sql, parameters, cancellationToken));
            var first = (await grid.ReadAsync<TFirst>()).AsList();
            var second = (await grid.ReadAsync<TSecond>()).AsList();
            return ((IReadOnlyList<TFirst>)first, (IReadOnlyList<TSecond>)second);
        }, cancellationToken);
    }

    public async Task<T> ExecuteInTransactionAsync<T>(Func<IDapperTransaction, CancellationToken, Task<T>> operation, CancellationToken cancellationToken = default)
    {
        await using var connection = connectionFactory.CreateConnection();
        await connection.OpenAsync(cancellationToken);
        await using var transaction = await connection.BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken);
        try
        {
            var result = await operation(new DapperTransaction(connection, transaction, logger), cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return result;
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Database transaction failed; rolling back.");
            await transaction.RollbackAsync(CancellationToken.None);
            throw;
        }
    }

    private async Task<T> WithConnectionAsync<T>(Func<NpgsqlConnection, Task<T>> operation, CancellationToken cancellationToken)
    {
        await using var connection = connectionFactory.CreateConnection();
        try
        {
            await connection.OpenAsync(cancellationToken);
            return await operation(connection);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Database operation failed.");
            throw;
        }
    }

    private static CommandDefinition Command(string sql, object? parameters, CancellationToken cancellationToken) =>
        new(sql, parameters, cancellationToken: cancellationToken);

    private sealed class DapperTransaction(NpgsqlConnection connection, NpgsqlTransaction transaction, ILogger logger) : IDapperTransaction
    {
        public async Task<IReadOnlyList<T>> QueryAsync<T>(string sql, object? parameters = null, CancellationToken cancellationToken = default)
        {
            try { return (await connection.QueryAsync<T>(new CommandDefinition(sql, parameters, transaction, cancellationToken: cancellationToken))).AsList(); }
            catch (Exception exception) { logger.LogError(exception, "Database operation in transaction failed."); throw; }
        }

        public async Task<int> ExecuteAsync(string sql, object? parameters = null, CancellationToken cancellationToken = default)
        {
            try { return await connection.ExecuteAsync(new CommandDefinition(sql, parameters, transaction, cancellationToken: cancellationToken)); }
            catch (Exception exception) { logger.LogError(exception, "Database operation in transaction failed."); throw; }
        }
    }
}
