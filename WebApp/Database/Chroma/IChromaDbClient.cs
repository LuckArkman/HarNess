using Database.Entities;

namespace Database.Chroma;

public interface IChromaDbClient
{
    Task AddOrUpdateVectorAsync(ConversationTurn turn, CancellationToken cancellationToken = default);
    Task<IEnumerable<ConversationTurn>> QuerySimilarAsync(Guid tenantId, float[] queryVector, int limit = 5, CancellationToken cancellationToken = default);
}