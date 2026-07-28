namespace SkillTree.DTOs;

public class AgentTrace
{
    public Guid TenantId { get; set; }
    public string Goal { get; set; } = string.Empty;
    public List<string> Steps { get; set; } = new();
    public List<string> ToolsUsed { get; set; } = new();
    public string Outcome { get; set; } = string.Empty;
}
