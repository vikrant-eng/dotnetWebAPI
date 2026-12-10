using MyApplication.Application.DTOs;
using MyApplication.Domain.Entities;

namespace MyApplication.Application.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<PagedResult<User>> GetPageAsync(int page, int pageSize, string? search, string sortBy, bool descending, CancellationToken cancellationToken);
    Task<User> CreateAsync(string name, string email, CancellationToken cancellationToken);
    Task<User?> UpdateAsync(Guid id, string name, string email, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken);
}
