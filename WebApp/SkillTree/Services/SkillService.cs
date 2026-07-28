using Database.Entities;
using Repositories.Interfaces;
using SkillTree.DTOs;
using SkillTree.Interfaces;

namespace SkillTree.Services;

public class SkillService : ISkillService
{
    private readonly ISkillRepository _skillRepository;
    private readonly IVectorizationService _vectorizationService;

    public SkillService(ISkillRepository skillRepository, IVectorizationService vectorizationService)
    {
        _skillRepository = skillRepository;
        _vectorizationService = vectorizationService;
    }

    public async Task<IEnumerable<SkillNode>> FindRelevantSkillsAsync(Guid tenantId, string prompt, CancellationToken cancellationToken = default)
    {
        // 1. Vetoriza o prompt recebido
        var queryEmbedding = await _vectorizationService.VectorizeTextAsync(prompt, cancellationToken);

        // 2. Busca por skills similares baseadas no vetor gerado (usando o Neo4j via repositório)
        var skills = await _skillRepository.FindSimilarSkillsAsync(tenantId, queryEmbedding, 3, cancellationToken);
        
        return skills;
    }

    public async Task<SkillNode> CreateSkillAsync(SkillCreationDto skillData, CancellationToken cancellationToken = default)
    {
        // Vetoriza a descrição (ou fluxo) para viabilizar a busca semântica futura
        var skillVector = await _vectorizationService.VectorizeTextAsync(skillData.Description, cancellationToken);

        var skillNode = new SkillNode
        {
            Id = Guid.NewGuid(),
            TenantId = skillData.TenantId,
            Name = skillData.Name,
            Description = skillData.Description,
            ExecutionFlow = skillData.ExecutionFlow,
            ToolsUsed = skillData.ToolsUsed,
            VectorEmbedding = skillVector,
            CreatedAt = DateTime.UtcNow
        };

        await _skillRepository.AddSkillAsync(skillNode, cancellationToken);

        return skillNode;
    }

    public async Task<SkillNode> LearnFromTraceAsync(AgentTrace trace, CancellationToken cancellationToken = default)
    {
        // Resume o trace em uma Skill
        var name = $"Skill for: {trace.Goal.Substring(0, Math.Min(trace.Goal.Length, 50))}...";
        var description = $"Goal: {trace.Goal}\nOutcome: {trace.Outcome}";
        var executionFlow = string.Join("\n", trace.Steps.Select((step, index) => $"{index + 1}. {step}"));

        var skillCreationDto = new SkillCreationDto
        {
            TenantId = trace.TenantId,
            Name = name,
            Description = description,
            ExecutionFlow = executionFlow,
            ToolsUsed = trace.ToolsUsed
        };

        return await CreateSkillAsync(skillCreationDto, cancellationToken);
    }
}
