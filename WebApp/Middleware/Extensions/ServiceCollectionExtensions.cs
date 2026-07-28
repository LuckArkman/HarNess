using Microsoft.Extensions.DependencyInjection;
using Middleware.Interfaces;
using Middleware.Services;

namespace Middleware.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddMiddlewareServices(this IServiceCollection services)
    {
        services.AddScoped<IUserService, UserService>();
        return services;
    }
}