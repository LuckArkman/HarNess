using Database.Interfaces;

namespace Database.Entities;

public class Skill : ITenantEntity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid TenantId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ExecutionPlanJson { get; set; } = string.Empty;
    public string Neo4jNodeId { get; set; } = string.Empty; // Referência ao Grafo no Neo4j
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}