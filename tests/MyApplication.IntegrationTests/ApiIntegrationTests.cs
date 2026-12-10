using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;

namespace MyApplication.IntegrationTests;

public sealed class ApiIntegrationTests : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client;
    public ApiIntegrationTests(ApiFactory factory) => _client = factory.CreateClient();

    [Fact]
    public async Task HealthEndpoint_ReturnsSuccessAndCorrelationId()
    {
        var response = await _client.GetAsync("/health");
        Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);
        Assert.True(response.Headers.Contains("X-Correlation-ID"));
    }

    [Fact]
    public async Task UsersEndpoint_RequiresAuthentication()
    {
        var response = await _client.GetAsync("/api/users");
        Assert.Equal(System.Net.HttpStatusCode.Unauthorized, response.StatusCode);
    }

}

public sealed class ApiFactory : WebApplicationFactory<Program>
{
    public ApiFactory()
    {
        Environment.SetEnvironmentVariable("Jwt__Issuer", "integration-tests");
        Environment.SetEnvironmentVariable("Jwt__Audience", "integration-tests-client");
        Environment.SetEnvironmentVariable("Jwt__SigningKey", "integration-test-only-secret-key-at-least-32-bytes");
        Environment.SetEnvironmentVariable("BootstrapAuth__Username", "integration-admin");
        Environment.SetEnvironmentVariable("BootstrapAuth__Password", "integration-password");
        Environment.SetEnvironmentVariable("ConnectionStrings__Default", "Host=127.0.0.1;Database=unused;Username=unused;Password=unused");
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration((_, configuration) => configuration.AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["Jwt:Issuer"] = "integration-tests",
            ["Jwt:Audience"] = "integration-tests-client",
            ["Jwt:SigningKey"] = "integration-test-only-secret-key-at-least-32-bytes",
            ["BootstrapAuth:Username"] = "integration-admin",
            ["BootstrapAuth:Password"] = "integration-password",
            ["ConnectionStrings:Default"] = "Host=127.0.0.1;Database=unused;Username=unused;Password=unused"
        }));
    }
}
