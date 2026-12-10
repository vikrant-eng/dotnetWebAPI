using MyApplication.Application.DTOs;
using MyApplication.Application.Interfaces;
using MyApplication.Domain.Entities;
using MyApplication.Domain.Exceptions;
using MyApplication.Infrastructure.Data.Interfaces;
using Npgsql;

namespace MyApplication.Infrastructure.Repositories;

public sealed class UserRepository(IDapperService dapper) : IUserRepository
{
    private const string UserColumns = "id AS Id, name AS Name, email AS Email, created_at AS CreatedAt, updated_at AS UpdatedAt";

    public Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        dapper.QueryFirstOrDefaultAsync<User>($"SELECT {UserColumns} FROM users WHERE id = @Id", new { Id = id }, cancellationToken);

    public async Task<PagedResult<User>> GetPageAsync(int page, int pageSize, string? search, string sortBy, bool descending, CancellationToken cancellationToken)
    {
        var orderColumn = sortBy.ToLowerInvariant() switch
        {
            "name" => "name",
            "email" => "email",
            "createdat" => "created_at",
            _ => "created_at"
        };
        var direction = descending ? "DESC" : "ASC";
        var offset = ((long)page - 1) * pageSize;
        var sql = $"""
            SELECT {UserColumns} FROM users
            WHERE (@Search IS NULL OR name ILIKE '%' || @Search || '%' OR email ILIKE '%' || @Search || '%')
            ORDER BY {orderColumn} {direction}, id
            LIMIT @PageSize OFFSET @Offset;
            SELECT COUNT(*)::bigint FROM users
            WHERE (@Search IS NULL OR name ILIKE '%' || @Search || '%' OR email ILIKE '%' || @Search || '%');
            """;
        var result = await dapper.QueryMultipleAsync<User, long>(sql, new { Search = string.IsNullOrWhiteSpace(search) ? null : search.Trim(), PageSize = pageSize, Offset = offset }, cancellationToken);
        return new PagedResult<User>(result.First, page, pageSize, result.Second.Single());
    }

    public async Task<User> CreateAsync(string name, string email, CancellationToken cancellationToken)
    {
        try
        {
            return await dapper.QuerySingleAsync<User>($"""
            INSERT INTO users (name, email) VALUES (@Name, @Email)
            RETURNING {UserColumns}
            """, new { Name = name, Email = email }, cancellationToken);
        }
        catch (PostgresException exception) when (exception.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            throw new ConflictException("A user with this email address already exists.");
        }
    }

    public async Task<User?> UpdateAsync(Guid id, string name, string email, CancellationToken cancellationToken)
    {
        try
        {
            return await dapper.QueryFirstOrDefaultAsync<User>($"""
            UPDATE users SET name = @Name, email = @Email, updated_at = now()
            WHERE id = @Id
            RETURNING {UserColumns}
            """, new { Id = id, Name = name, Email = email }, cancellationToken);
        }
        catch (PostgresException exception) when (exception.SqlState == PostgresErrorCodes.UniqueViolation)
        {
            throw new ConflictException("A user with this email address already exists.");
        }
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken) =>
        await dapper.ExecuteAsync("DELETE FROM users WHERE id = @Id", new { Id = id }, cancellationToken) == 1;
}
