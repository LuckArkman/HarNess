using Microsoft.Extensions.DependencyInjection;
using SkillTree.Interfaces;
using SkillTree.Services;

namespace SkillTree.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddSkillTreeServices(this IServiceCollection services)
    {
        services.AddScoped<IVectorizationService, VectorizationService>();
        services.AddScoped<ISkillService, SkillService>();
        
        return services;
    }
}
