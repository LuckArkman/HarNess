using Database.Entities;

namespace Repositories.Interfaces;

public interface IConversationRepository
{
    Task SaveTurnAsync(ConversationTurn turn, CancellationToken cancellationToken = default);
    Task<IEnumerable<ConversationTurn>> GetContextBySimilarityAsync(Guid tenantId, string currentPrompt, int limit = 5, CancellationToken cancellationToken = default);
}