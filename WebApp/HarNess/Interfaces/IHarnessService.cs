using HarNess.Models;

namespace HarNess.Interfaces;

public interface IHarnessService
{
    Task<HarnessResult> AnalyzePromptAsync(string prompt, CancellationToken cancellationToken = default);
}
