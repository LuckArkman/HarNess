using Microsoft.AspNetCore.Http;
using Database.Interfaces;

namespace Middleware.Http;

public class TenantMiddleware
{
    private readonly RequestDelegate _next;

    public TenantMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, ITenantContext tenantContext)
    {
        // 1. Prioridade: Extrai a Claim "TenantId" do Token JWT
        var tenantClaim = context.User?.FindFirst("TenantId")?.Value;

        if (Guid.TryParse(tenantClaim, out var tenantGuidFromClaim))
        {
            tenantContext.TenantId = tenantGuidFromClaim;
        }
        // 2. Fallback: Se for requisição isenta de Auth, tenta obter do Header 'X-Tenant-ID'
        else if (context.Request.Headers.TryGetValue("X-Tenant-ID", out var headerTenant) &&
                 Guid.TryParse(headerTenant, out var headerTenantGuid))
        {
            tenantContext.TenantId = headerTenantGuid;
        }

        await _next(context);
    }
}