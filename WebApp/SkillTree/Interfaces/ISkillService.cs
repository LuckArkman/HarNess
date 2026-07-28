using Database.Entities;
using SkillTree.DTOs;

namespace SkillTree.Interfaces;

public interface ISkillService
{
    Task<IEnumerable<SkillNode>> FindRelevantSkillsAsync(Guid tenantId, string prompt, CancellationToken cancellationToken = default);
    Task<SkillNode> CreateSkillAsync(SkillCreationDto skillData, CancellationToken cancellationToken = default);
    Task<SkillNode> LearnFromTraceAsync(AgentTrace trace, CancellationToken cancellationToken = default);
}
