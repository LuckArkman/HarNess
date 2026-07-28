namespace Middleware.Interfaces;

public interface IContextService
{
    Task<string> GetConversationHistoryAsync(Guid tenantId, Guid userId, Guid conversationId, CancellationToken cancellationToken = default);
}
