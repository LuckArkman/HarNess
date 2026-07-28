using Database.Interfaces;

namespace Database.Entities;

public class ConversationTurn : ITenantEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid TenantId { get; set; }
    public Guid UserId { get; set; }
    public string PromptText { get; set; } = string.Empty;
    public string AgentResponseText { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    // Vetor de Embedding (gerado pela LLM/Embedding Model)
    public float[]? VectorEmbedding { get; set; }
}