using Database.Interfaces;
using HarNess.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Middleware.Interfaces;
using Middleware.DTOs;
using SkillTree.DTOs;
using SkillTree.Interfaces;
using WebApp.DTOs;

namespace WebApp.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
[Authorize]
public class AgentController : ControllerBase
{
    private readonly ISkillService _skillService;
    private readonly ITenantContext _tenantContext;
    private readonly ICurrentUserService _currentUserService;
    private readonly IHarnessService _harnessService;
    private readonly IContextService _contextService;
    private readonly IAiEngine _aiEngine;

    public AgentController(
        ISkillService skillService, 
        ITenantContext tenantContext,
        ICurrentUserService currentUserService,
        IHarnessService harnessService,
        IContextService contextService,
        IAiEngine aiEngine)
    {
        _skillService = skillService;
        _tenantContext = tenantContext;
        _currentUserService = currentUserService;
        _harnessService = harnessService;
        _contextService = contextService;
        _aiEngine = aiEngine;
    }

    /// <summary>
    /// Ponto de entrada principal do orquestrador de Agentes de IA.
    /// Valida o input do usuário, carrega o contexto histórico, extrai skills relevantes e processa via IA.
    /// </summary>
    /// <param name="request">O prompt de entrada e o id da conversa atual</param>
    /// <param name="cancellationToken">Token de cancelamento da requisição assíncrona</param>
    /// <response code="200">Retorna a resposta processada pelo motor de Inteligência Artificial.</response>
    /// <response code="400">Retorna quando o prompt for vazio ou mal formatado.</response>
    /// <response code="403">Retorna quando o HarNess identificar uma tentativa de Jailbreak ou ataque.</response>
    [HttpPost("prompt")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Prompt([FromBody] AgentPromptRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Prompt))
            return BadRequest(new { message = "O prompt não pode ser vazio." });

        if (!_tenantContext.TenantId.HasValue)
            return Unauthorized(new { message = "Contexto de Tenant inválido." });

        var tenantId = _tenantContext.TenantId.Value;
        var userId = _currentUserService.UserId;

        // 1. Segurança: Analisa o prompt via Harness
        var harnessResult = await _harnessService.AnalyzePromptAsync(request.Prompt, cancellationToken);
        if (!harnessResult.IsSafe)
        {
            return StatusCode(StatusCodes.Status403Forbidden, new 
            { 
                message = "O prompt falhou nas verificações de segurança.", 
                threats = harnessResult.DetectedThreats 
            });
        }

        // 2. Histórico da Conversa
        var history = await _contextService.GetConversationHistoryAsync(tenantId, userId.Value, request.ConversationId, cancellationToken);

        // 3. Skills Relevantes
        var skills = await _skillService.FindRelevantSkillsAsync(tenantId, request.Prompt, cancellationToken);

        // 4. Montar o Contexto do Motor de IA
        var aiContext = new AiPromptContext
        {
            SanitizedPrompt = request.Prompt,
            ConversationHistory = history,
            RelevantSkills = skills
        };

        // 5. Acionar o Motor de IA
        var aiResponse = await _aiEngine.ProcessPromptAsync(aiContext, cancellationToken);

        return Ok(new { Response = aiResponse });
    }

    /// <summary>
    /// Recebe o rastreio (Trace) do raciocínio do Agente e o transforma em uma nova Skill reutilizável.
    /// </summary>
    [HttpPost("learn")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Learn([FromBody] AgentTrace trace, CancellationToken cancellationToken)
    {
        if (trace == null || string.IsNullOrWhiteSpace(trace.Goal))
        {
            return BadRequest(new { message = "O rastro do agente (AgentTrace) é inválido ou está vazio." });
        }

        // Garante que a skill será salva no Tenant do usuário logado que disparou a ação
        trace.TenantId = _tenantContext.TenantId.Value;

        var skillNode = await _skillService.LearnFromTraceAsync(trace, cancellationToken);

        return CreatedAtAction(nameof(Learn), new { id = skillNode.Id }, new { message = "Skill aprendida com sucesso.", skillId = skillNode.Id });
    }
}
