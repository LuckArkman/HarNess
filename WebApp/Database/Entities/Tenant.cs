namespace Database.Entities;

public class Tenant
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty; // Ex: "acme-corp", usado para rotas/subdomínios
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Relacionamento: 1 Tenant possui N Usuários
    public ICollection<User> Users { get; set; } = new List<User>();
}