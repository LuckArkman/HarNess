using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Neo4j.Driver;

namespace Database.Neo4j;

public class Neo4jService : INeo4jService
{
    private readonly IDriver _driver;
    private readonly ILogger<Neo4jService> _logger;

    public Neo4jService(IConfiguration configuration, ILogger<Neo4jService> logger)
    {
        _logger = logger;
        var uri = configuration["Neo4j:Uri"] ?? "bolt://localhost:7687";
        var user = configuration["Neo4j:Username"] ?? "neo4j";
        var password = configuration["Neo4j:Password"] ?? "password123";

        _driver = GraphDatabase.Driver(uri, AuthTokens.Basic(user, password));
        _logger.LogInformation("Driver do Neo4j inicializado com sucesso no endereço: {Uri}", uri);
    }

    public IAsyncSession CreateSession()
    {
        return _driver.AsyncSession();
    }

    public async ValueTask DisposeAsync()
    {
        await _driver.DisposeAsync();
        GC.SuppressFinalize(this);
    }
}