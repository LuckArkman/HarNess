using Database.Interfaces;

namespace Middleware.Services;

public class TenantContext : ITenantContext
{
    public Guid? TenantId { get; set; }
}