using Database.Contexts;
using Database.Entities;
using Database.Chroma;
using Repositories.Interfaces;

namespace Repositories.Implementations;

public class ConversationRepository : IConversationRepository
{
    private readonly PostgresDbContext _pgContext;
    private readonly IChromaDbClient _chromaClient;

    public ConversationRepository(PostgresDbContext pgContext, IChromaDbClient chromaClient)
    {
        _pgContext = pgContext;
        _chromaClient = chromaClient;
    }

    public async Task SaveTurnAsync(ConversationTurn turn, CancellationToken cancellationToken = default)
    {
        // 1. Grava o histórico estruturado no PostgreSQL (Tabela ConversationHistories)
        var historyRecord = new ConversationHistory
        {
            Id = turn.Id,
            TenantId = turn.TenantId,
            UserId = turn.UserId,
            UserPrompt = turn.PromptText,
            AgentResponse = turn.AgentResponseText,
            ChromaVectorId = turn.Id.ToString(),
            CreatedAt = turn.Timestamp
        };

        await _pgContext.ConversationHistories.AddAsync(historyRecord, cancellationToken);
        await _pgContext.SaveChangesAsync(cancellationToken);

        // 2. Grava o vetor e metadados no ChromaDB para busca semântica futura
        await _chromaClient.AddOrUpdateVectorAsync(turn, cancellationToken);
    }

    public async Task<IEnumerable<ConversationTurn>> GetContextBySimilarityAsync(Guid tenantId, string currentPrompt, int limit = 5, CancellationToken cancellationToken = default)
    {
        // Placeholder: Gera um vetor fictício a partir do texto do prompt para a consulta
        float[] queryEmbedding = GenerateMockEmbedding(currentPrompt);

        // Busca os fragmentos de conversa semanticamente mais similares dentro do escopo do Tenant
        return await _chromaClient.QuerySimilarAsync(tenantId, queryEmbedding, limit, cancellationToken);
    }

    private static float[] GenerateMockEmbedding(string text)
    {
        // Gerador temporário até inclusão do serviço de Embeddings na Sprint do Agent Pipeline
        var vector = new float[1536];
        int hash = text.GetHashCode();
        var rand = new Random(hash);
        for (int i = 0; i < 1536; i++) vector[i] = (float)rand.NextDouble();
        return vector;
    }
}