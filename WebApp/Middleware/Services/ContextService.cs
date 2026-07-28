using Middleware.Interfaces;
using Repositories.Interfaces;

namespace Middleware.Services;

public class ContextService : IContextService
{
    private readonly IConversationRepository _conversationRepository;

    public ContextService(IConversationRepository conversationRepository)
    {
        _conversationRepository = conversationRepository;
    }

    public async Task<string> GetConversationHistoryAsync(Guid tenantId, Guid userId, Guid conversationId, CancellationToken cancellationToken = default)
    {
        // Mockado temporariamente, no repositório final buscaríamos os turnos da conversa.
        return await Task.FromResult("No previous conversation history.");
    }
}
