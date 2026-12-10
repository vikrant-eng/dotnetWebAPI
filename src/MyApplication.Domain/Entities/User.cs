namespace MyApplication.Domain.Entities;

public sealed record User(Guid Id, string Name, string Email, DateTimeOffset CreatedAt, DateTimeOffset UpdatedAt);
