using System.Net.Http.Json;
using System.Text.Json;
using Database.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Database.Chroma;

public class ChromaDbClient : IChromaDbClient
{
    private readonly HttpClient _httpClient;
    private readonly string _collectionName;
    private readonly ILogger<ChromaDbClient> _logger;

    public ChromaDbClient(HttpClient httpClient, IConfiguration configuration, ILogger<ChromaDbClient> logger)
    {
        _httpClient = httpClient;
        var serverUrl = configuration["ChromaDb:ServerUrl"] ?? "http://localhost:8000";
        _httpClient.BaseAddress = new Uri(serverUrl);
        _collectionName = configuration["ChromaDb:CollectionName"] ?? "conversation_history";
        _logger = logger;
    }

    public async Task AddOrUpdateVectorAsync(ConversationTurn turn, CancellationToken cancellationToken = default)
    {
        try
        {
            // Garantir que a coleção existe
            await EnsureCollectionExistsAsync(cancellationToken);

            var payload = new
            {
                ids = new[] { turn.Id.ToString() },
                embeddings = new[] { turn.VectorEmbedding ?? GeneratePlaceholderVector() },
                metadatas = new[]
                {
                    new Dictionary<string, object>
                    {
                        { "tenantId", turn.TenantId.ToString() },
                        { "userId", turn.UserId.ToString() },
                        { "timestamp", turn.Timestamp.ToString("o") }
                    }
                },
                documents = new[] { $"User: {turn.PromptText} | Agent: {turn.AgentResponseText}" }
            };

            var response = await _httpClient.PostAsJsonAsync($"/api/v1/collections/{_collectionName}/add", payload, cancellationToken);
            response.EnsureSuccessStatusCode();

            _logger.LogInformation("Turno de conversa {TurnId} salvo no ChromaDB com sucesso.", turn.Id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao gravar vetor no ChromaDB para o Tenant {TenantId}", turn.TenantId);
            throw;
        }
    }

    public async Task<IEnumerable<ConversationTurn>> QuerySimilarAsync(Guid tenantId, float[] queryVector, int limit = 5, CancellationToken cancellationToken = default)
    {
        try
        {
            await EnsureCollectionExistsAsync(cancellationToken);

            // Consulta com Filtro de Isolamento por TenantId nas metadatas do ChromaDB
            var payload = new
            {
                query_embeddings = new[] { queryVector },
                n_results = limit,
                where = new Dictionary<string, object>
                {
                    { "tenantId", tenantId.ToString() } // GARANTE O ISOLAMENTO MULTI-TENANT NO BANCO VETORIAL
                }
            };

            var response = await _httpClient.PostAsJsonAsync($"/api/v1/collections/{_collectionName}/query", payload, cancellationToken);
            response.EnsureSuccessStatusCode();

            var jsonResult = await response.Content.ReadFromJsonAsync<JsonElement>(cancellationToken: cancellationToken);
            
            var turns = new List<ConversationTurn>();
            if (jsonResult.TryGetProperty("ids", out var idsElement) && idsElement.GetArrayLength() > 0)
            {
                var firstIdsList = idsElement[0];
                var documentsList = jsonResult.GetProperty("documents")[0];

                for (int i = 0; i < firstIdsList.GetArrayLength(); i++)
                {
                    turns.Add(new ConversationTurn
                    {
                        Id = Guid.Parse(firstIdsList[i].GetString()!),
                        TenantId = tenantId,
                        PromptText = documentsList[i].GetString() ?? string.Empty
                    });
                }
            }

            return turns;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao buscar vetores similares no ChromaDB para o Tenant {TenantId}", tenantId);
            return Enumerable.Empty<ConversationTurn>();
        }
    }

    private async Task EnsureCollectionExistsAsync(CancellationToken cancellationToken)
    {
        var response = await _httpClient.PostAsJsonAsync("/api/v1/collections", new { name = _collectionName }, cancellationToken);
        // Retorna sucesso mesmo se a coleção já existir
    }

    private static float[] GeneratePlaceholderVector(int dimensions = 1536)
    {
        // Placeholder de vetor nulo/aleatório até integração com o modelo de embedding real (SBERT/OpenAI)
        var random = new Random();
        var vector = new float[dimensions];
        for (int i = 0; i < dimensions; i++) vector[i] = (float)random.NextDouble();
        return vector;
    }
}