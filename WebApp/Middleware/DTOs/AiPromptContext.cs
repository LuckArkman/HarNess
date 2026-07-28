using Database.Entities;

namespace Middleware.DTOs;

public class AiPromptContext
{
    public string SanitizedPrompt { get; set; } = string.Empty;
    public string ConversationHistory { get; set; } = string.Empty;
    public IEnumerable<SkillNode> RelevantSkills { get; set; } = Enumerable.Empty<SkillNode>();
}
