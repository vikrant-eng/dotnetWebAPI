using FluentValidation;
using MyApplication.Application.DTOs;
using MyApplication.Application.Interfaces;
using MyApplication.Domain.Entities;
using MyApplication.Domain.Exceptions;

namespace MyApplication.Application.Services;

public sealed class UserService(IUserRepository repository, IValidator<CreateUserRequest> createValidator, IValidator<UpdateUserRequest> updateValidator) : IUserService
{
    public async Task<UserDto> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        ToDto(await repository.GetByIdAsync(id, cancellationToken) ?? throw new NotFoundException($"User '{id}' was not found."));

    public async Task<PagedResult<UserDto>> GetPageAsync(int page, int pageSize, string? search, string sortBy, bool descending, CancellationToken cancellationToken)
    {
        var result = await repository.GetPageAsync(page, pageSize, search, sortBy, descending, cancellationToken);
        return new PagedResult<UserDto>(result.Items.Select(ToDto).ToArray(), result.Page, result.PageSize, result.TotalCount);
    }

    public async Task<UserDto> CreateAsync(CreateUserRequest request, CancellationToken cancellationToken)
    {
        await createValidator.ValidateAndThrowAsync(request, cancellationToken);
        return ToDto(await repository.CreateAsync(request.Name.Trim(), request.Email.Trim(), cancellationToken));
    }

    public async Task<UserDto> UpdateAsync(Guid id, UpdateUserRequest request, CancellationToken cancellationToken)
    {
        await updateValidator.ValidateAndThrowAsync(request, cancellationToken);
        return ToDto(await repository.UpdateAsync(id, request.Name.Trim(), request.Email.Trim(), cancellationToken)
            ?? throw new NotFoundException($"User '{id}' was not found."));
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        if (!await repository.DeleteAsync(id, cancellationToken))
            throw new NotFoundException($"User '{id}' was not found.");
    }

    private static UserDto ToDto(User user) => new(user.Id, user.Name, user.Email, user.CreatedAt, user.UpdatedAt);
}
