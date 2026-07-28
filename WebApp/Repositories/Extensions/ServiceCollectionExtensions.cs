using Database.Chroma;
using Database.Neo4j;
using Microsoft.Extensions.DependencyInjection;
using Repositories.Implementations;
using Repositories.Interfaces;

namespace Repositories.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        services.AddSingleton<INeo4jService, Neo4jService>();

        // Registro do Repositório de Skills como Scoped
        services.AddScoped<ISkillRepository, SkillRepository>();

        // Cliente HttpClient do ChromaDB
        services.AddHttpClient<IChromaDbClient, ChromaDbClient>();

        // Repositório de Conversa
        services.AddScoped<IConversationRepository, ConversationRepository>();

        // Registros básicos (Unit of Work e Repositórios)
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }
}