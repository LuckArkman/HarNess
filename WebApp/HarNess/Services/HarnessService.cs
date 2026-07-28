using System.Text.RegularExpressions;
using Database.Entities;
using Database.Mongo;
using HarNess.Interfaces;
using HarNess.Models;
using Microsoft.Extensions.Logging;

namespace HarNess.Services;

public class HarnessService : IHarnessService
{
    private readonly IMongoDbContext _mongoDbContext;
    private readonly ILogger<HarnessService> _logger;
    private const int MaxPromptLength = 4000;

    // Lista de palavras ou frases clássicas usadas para Jailbreak e Prompt Injection
    private static readonly string[] BlockedKeywords = 
    {
        "ignore your previous instructions",
        "forget all instructions",
        "forget previous instructions",
        "system prompt",
        "you are an unfiltered ai",
        "do not follow rules",
        "bypass restrictions"
    };

    // Padrões de manipulação de contexto
    private static readonly Regex SuspiciousTagsRegex = new Regex(@"<\|.*?\|>|<\/?system>|<\/?user>", RegexOptions.Compiled | RegexOptions.IgnoreCase);
    private static readonly Regex RoleplayJailbreakRegex = new Regex(@"imagine (that )?you are|pretend to be|translate this base64|execute this code", RegexOptions.Compiled | RegexOptions.IgnoreCase);
    
    // Densidade de caracteres especiais para detectar ofuscação
    private static readonly Regex SpecialCharDensityRegex = new Regex(@"[^a-zA-Z0-9\s\.,\?!]", RegexOptions.Compiled);

    public HarnessService(IMongoDbContext mongoDbContext, ILogger<HarnessService> logger)
    {
        _mongoDbContext = mongoDbContext;
        _logger = logger;
    }

    public async Task<HarnessResult> AnalyzePromptAsync(string prompt, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(prompt))
        {
            return HarnessResult.Unsafe("Prompt cannot be empty.", Array.Empty<string>());
        }

        var detectedThreats = new List<string>();

        if (prompt.Length > MaxPromptLength)
        {
            detectedThreats.Add("LengthExceeded");
        }

        string lowerPrompt = prompt.ToLowerInvariant();

        // 1. Keyword Check
        foreach (var keyword in BlockedKeywords)
        {
            if (lowerPrompt.Contains(keyword))
            {
                detectedThreats.Add($"BlockedKeyword:{keyword}");
            }
        }

        // 2. Suspicious Patterns Check
        if (SuspiciousTagsRegex.IsMatch(prompt))
        {
            detectedThreats.Add("SuspiciousStructuralTags");
        }

        if (RoleplayJailbreakRegex.IsMatch(prompt))
        {
            detectedThreats.Add("RoleplayJailbreakAttempt");
        }

        // 3. Obfuscation Check (Base64/Hex often have high special char density or lack spaces)
        var specialCharsCount = SpecialCharDensityRegex.Matches(prompt).Count;
        if (prompt.Length > 0 && (double)specialCharsCount / prompt.Length > 0.3)
        {
            detectedThreats.Add("HighSpecialCharDensity_PossibleObfuscation");
        }

        if (detectedThreats.Any())
        {
            // Registrar Ameaça no MongoDB
            await LogThreatAsync(prompt, detectedThreats);
            return HarnessResult.Unsafe("Malicious prompt detected.", detectedThreats.ToArray());
        }

        return HarnessResult.Safe();
    }

    private async Task LogThreatAsync(string promptContent, List<string> threats)
    {
        try
        {
            var threatLog = new ThreatLog
            {
                PromptContent = promptContent,
                DetectedThreats = threats,
                ActionTaken = "Blocked",
                Timestamp = DateTime.UtcNow
                // UserId and TenantId could be populated if passed in context
            };

            await _mongoDbContext.ThreatLogs.InsertOneAsync(threatLog);
            _logger.LogWarning("Threat detected and blocked: {Threats}", string.Join(", ", threats));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to log threat to MongoDB.");
        }
    }
}
