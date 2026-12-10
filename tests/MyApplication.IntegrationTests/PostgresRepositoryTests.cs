using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using MyApplication.Infrastructure.Data.ConnectionFactory;
using MyApplication.Infrastructure.Data.Services;
using MyApplication.Infrastructure.Repositories;

namespace MyApplication.IntegrationTests;

public sealed class PostgresRepositoryTests
{
    [PostgresFact]
    public async Task UserRepository_CreatesAndDeletesUser_WhenPostgresIsConfigured()
    {
        var connectionString = Environment.GetEnvironmentVariable("POSTGRES_TEST_CONNECTION");
        var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["ConnectionStrings:Default"] = connectionString
        }).Build();
        var dapper = new DapperService(new NpgsqlConnectionFactory(config.GetConnectionString("Default")!), NullLogger<DapperService>.Instance);
        var repository = new UserRepository(dapper);
        var email = $"test-{Guid.NewGuid():N}@example.test";
        var user = await repository.CreateAsync("Integration Test", email, default);
        try
        {
            Assert.Equal(email, user.Email);
            Assert.NotNull(await repository.GetByIdAsync(user.Id, default));
            var page = await repository.GetPageAsync(1, 100, "Integration Test", "createdAt", true, default);
            Assert.Contains(page.Items, item => item.Id == user.Id);
            var updated = await repository.UpdateAsync(user.Id, "Integration Test Updated", email, default);
            Assert.Equal("Integration Test Updated", updated?.Name);
        }
        finally
        {
            Assert.True(await repository.DeleteAsync(user.Id, default));
        }
    }
}

public sealed class PostgresFactAttribute : FactAttribute
{
    public PostgresFactAttribute()
    {
        if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("POSTGRES_TEST_CONNECTION")))
            Skip = "Set POSTGRES_TEST_CONNECTION and apply database/001_create_users.sql to run PostgreSQL integration tests.";
    }
}
