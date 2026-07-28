namespace SkillTree.DTOs;

public class SkillCreationDto
{
    public Guid TenantId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ExecutionFlow { get; set; } = string.Empty;
    public List<string> ToolsUsed { get; set; } = new();
}
