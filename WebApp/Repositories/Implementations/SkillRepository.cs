using Database.Entities;
using Database.Neo4j;
using Neo4j.Driver;
using Repositories.Interfaces;

namespace Repositories.Implementations;

public class SkillRepository : ISkillRepository
{
    private readonly INeo4jService _neo4jService;

    public SkillRepository(INeo4jService neo4jService)
    {
        _neo4jService = neo4jService;
    }

    public async Task AddSkillAsync(SkillNode skill, CancellationToken cancellationToken = default)
    {
        await using var session = _neo4jService.CreateSession();

        // Cypher Query para criar um Nó (:Skill) no Grafo
        string cypherQuery = @"
            CREATE (s:Skill {
                id: $id,
                tenantId: $tenantId,
                name: $name,
                description: $description,
                executionFlow: $executionFlow,
                toolsUsed: $toolsUsed,
                embedding: $embedding,
                createdAt: $createdAt
            })
            RETURN s.id";

        var parameters = new Dictionary<string, object>
        {
            { "id", skill.Id.ToString() },
            { "tenantId", skill.TenantId.ToString() },
            { "name", skill.Name },
            { "description", skill.Description },
            { "executionFlow", skill.ExecutionFlow },
            { "toolsUsed", skill.ToolsUsed },
            { "embedding", skill.VectorEmbedding ?? GenerateMockEmbedding(skill.Description) },
            { "createdAt", skill.CreatedAt.ToString("o") }
        };

        await session.ExecuteWriteAsync(async tx =>
        {
            await tx.RunAsync(cypherQuery, parameters);
        });
    }

    public async Task<IEnumerable<SkillNode>> FindSimilarSkillsAsync(Guid tenantId, float[] queryEmbedding, int limit = 3, CancellationToken cancellationToken = default)
    {
        await using var session = _neo4jService.CreateSession();

        // Utiliza a função oficial db.index.vector.queryNodes para busca de similaridade (k-NN)
        // Requer que o índice vetorial 'skills_vector_index' tenha sido criado previamente no Neo4j.
        string cypherQuery = @"
            CALL db.index.vector.queryNodes('skills_vector_index', $limit, $queryEmbedding)
            YIELD node AS s, score
            WHERE s.tenantId = $tenantId
            RETURN s.id AS id, 
                   s.tenantId AS tenantId, 
                   s.name AS name, 
                   s.description AS description, 
                   s.executionFlow AS executionFlow, 
                   s.toolsUsed AS toolsUsed,
                   s.createdAt AS createdAt,
                   score
            ORDER BY score DESC";

        var parameters = new Dictionary<string, object>
        {
            { "tenantId", tenantId.ToString() },
            { "limit", limit },
            { "queryEmbedding", queryEmbedding }
        };

        var skills = new List<SkillNode>();

        await session.ExecuteReadAsync(async tx =>
        {
            var result = await tx.RunAsync(cypherQuery, parameters);
            while (await result.FetchAsync())
            {
                var record = result.Current;
                skills.Add(new SkillNode
                {
                    Id = Guid.Parse(record["id"].As<string>()),
                    TenantId = Guid.Parse(record["tenantId"].As<string>()),
                    Name = record["name"].As<string>(),
                    Description = record["description"].As<string>(),
                    ExecutionFlow = record["executionFlow"].As<string>(),
                    ToolsUsed = record["toolsUsed"].As<List<string>>(),
                    CreatedAt = DateTime.Parse(record["createdAt"].As<string>())
                });
            }
        });

        return skills;
    }

    private static float[] GenerateMockEmbedding(string text)
    {
        var vector = new float[1536];
        int hash = text.GetHashCode();
        var rand = new Random(hash);
        for (int i = 0; i < 1536; i++) vector[i] = (float)rand.NextDouble();
        return vector;
    }
}