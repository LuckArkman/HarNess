using Database.Interfaces;

namespace Database.Entities;

public class SkillNode : ITenantEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid TenantId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ExecutionFlow { get; set; } = string.Empty; // JSON contendo a sequência de passos
    public List<string> ToolsUsed { get; set; } = new();
    public float[]? VectorEmbedding { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}