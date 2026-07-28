using Neo4j.Driver;

namespace Database.Neo4j;

public interface INeo4jService : IAsyncDisposable
{
    IAsyncSession CreateSession();
}