using HarNess.Interfaces;
using HarNess.Services;
using Microsoft.Extensions.DependencyInjection;

namespace HarNess.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddHarnessServices(this IServiceCollection services)
    {
        services.AddScoped<IHarnessService, HarnessService>();
        return services;
    }
}
