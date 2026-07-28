using Database.Interfaces;

namespace Database.Entities;

public class ConversationHistory : ITenantEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid TenantId { get; set; }
    public Guid UserId { get; set; }
    public string UserPrompt { get; set; } = string.Empty;
    public string AgentResponse { get; set; } = string.Empty;
    public string ChromaVectorId { get; set; } = string.Empty; // Referência ao vetor no ChromaDB
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public User User { get; set; } = null!;
}