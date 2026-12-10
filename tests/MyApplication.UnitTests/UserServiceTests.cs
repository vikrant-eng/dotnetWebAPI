using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MyApplication.Application;
using MyApplication.Application.DTOs;
using MyApplication.Application.Interfaces;
using MyApplication.Application.Services;
using MyApplication.Application.Validators;
using MyApplication.Domain.Entities;
using MyApplication.Domain.Exceptions;
using MyApplication.Infrastructure;
using MyApplication.Infrastructure.Data.Interfaces;

namespace MyApplication.UnitTests;

public sealed class UserServiceTests
{
    [Fact]
    public async Task CreateAsync_RejectsInvalidEmail()
    {
        var service = CreateService(new FakeUserRepository());
        await Assert.ThrowsAsync<ValidationException>(() => service.CreateAsync(new CreateUserRequest("Ada", "not-an-email"), default));
    }

    [Fact]
    public async Task GetByIdAsync_ThrowsWhenUserIsMissing()
    {
        var service = CreateService(new FakeUserRepository());
        await Assert.ThrowsAsync<NotFoundException>(() => service.GetByIdAsync(Guid.NewGuid(), default));
    }

    [Fact]
    public void DependencyInjection_RegistersApplicationAndDatabaseAbstractions()
    {
        var configuration = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["ConnectionStrings:Default"] = "Host=localhost;Database=sample;Username=sample;Password=sample"
        }).Build();
        var services = new ServiceCollection().AddLogging();
        services.AddApplication();
        services.AddInfrastructure(configuration);
        using var provider = services.BuildServiceProvider();

        Assert.IsType<UserService>(provider.GetRequiredService<IUserService>());
        Assert.IsAssignableFrom<IDapperService>(provider.GetRequiredService<IDapperService>());
        Assert.IsAssignableFrom<IDbConnectionFactory>(provider.GetRequiredService<IDbConnectionFactory>());
        Assert.IsAssignableFrom<IValidator<CreateUserRequest>>(provider.GetRequiredService<IValidator<CreateUserRequest>>());
    }

    private static IUserService CreateService(IUserRepository repository) => new UserService(repository,
        new CreateUserRequestValidator(), new UpdateUserRequestValidator());

    private sealed class FakeUserRepository : IUserRepository
    {
        public Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken) => Task.FromResult<User?>(null);
        public Task<PagedResult<User>> GetPageAsync(int page, int pageSize, string? search, string sortBy, bool descending, CancellationToken cancellationToken) =>
            Task.FromResult(new PagedResult<User>(Array.Empty<User>(), page, pageSize, 0));
        public Task<User> CreateAsync(string name, string email, CancellationToken cancellationToken) =>
            Task.FromResult(new User(Guid.NewGuid(), name, email, DateTimeOffset.UtcNow, DateTimeOffset.UtcNow));
        public Task<User?> UpdateAsync(Guid id, string name, string email, CancellationToken cancellationToken) => Task.FromResult<User?>(null);
        public Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken) => Task.FromResult(false);
    }
}
