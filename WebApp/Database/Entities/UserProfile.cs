namespace Database.Entities;

public class UserProfile
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public string? Bio { get; set; }
    public string? AvatarUrl { get; set; }
    public string Role { get; set; } = "User"; // Ex: Admin, User, Manager
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Relacionamento: 1 UserProfile pertence a 1 User
    public User User { get; set; } = null!;
}