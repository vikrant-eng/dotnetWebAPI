namespace MyApplication.Application.DTOs;

public sealed record UserDto(Guid Id, string Name, string Email, DateTimeOffset CreatedAt, DateTimeOffset UpdatedAt);
