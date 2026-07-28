using Database.Entities;

namespace Repositories.Interfaces;

public interface ISkillRepository
{
    Task AddSkillAsync(SkillNode skill, CancellationToken cancellationToken = default);
    Task<IEnumerable<SkillNode>> FindSimilarSkillsAsync(Guid tenantId, float[] queryEmbedding, int limit = 3, CancellationToken cancellationToken = default);
}