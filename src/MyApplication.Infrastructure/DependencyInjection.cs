using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MyApplication.Application.Interfaces;
using MyApplication.Infrastructure.Data.ConnectionFactory;
using MyApplication.Infrastructure.Data.Interfaces;
using MyApplication.Infrastructure.Data.Services;
using MyApplication.Infrastructure.Repositories;

namespace MyApplication.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Default");
        services.AddSingleton<IDbConnectionFactory>(_ => new NpgsqlConnectionFactory(connectionString
            ?? throw new InvalidOperationException("Connection string 'Default' is not configured.")));
        services.AddScoped<IDapperService, DapperService>();
        services.AddScoped<IUserRepository, UserRepository>();
        return services;
    }
}
