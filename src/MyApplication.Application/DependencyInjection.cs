using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using MyApplication.Application.Interfaces;
using MyApplication.Application.Services;

namespace MyApplication.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);
        services.AddScoped<IUserService, UserService>();
        return services;
    }
}
