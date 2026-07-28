using Middleware.DTOs;
using Middleware.Interfaces;

namespace Middleware.Services;

public class MockAiEngine : IAiEngine
{
    public Task<string> ProcessPromptAsync(AiPromptContext context, CancellationToken cancellationToken = default)
    {
        // Simula o delay de resposta de uma LLM real
        var skillsCount = context.RelevantSkills.Count();
        
        string response = $"""
        [MOCK AI ENGINE RESPONSE]
        Hello! I am the AI Engine Mock.
        I received your sanitized prompt: "{context.SanitizedPrompt}"
        I have loaded {skillsCount} relevant skills from my Neo4j long-term memory.
        Conversation history length provided: {context.ConversationHistory.Length} characters.
        
        Everything is orchestrated correctly. Ready for real inference!
        """;
        
        return Task.FromResult(response);
    }
}
