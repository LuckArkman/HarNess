using Middleware.DTOs;

namespace Middleware.Interfaces;

public interface IAiEngine
{
    Task<string> ProcessPromptAsync(AiPromptContext context, CancellationToken cancellationToken = default);
}
