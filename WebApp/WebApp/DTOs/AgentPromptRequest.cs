namespace WebApp.DTOs;

public class AgentPromptRequest
{
    public Guid ConversationId { get; set; }
    public string Prompt { get; set; } = string.Empty;
}
