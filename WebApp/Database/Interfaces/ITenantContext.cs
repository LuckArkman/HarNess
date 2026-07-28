namespace Database.Interfaces;

public interface ITenantContext
{
    Guid? TenantId { get; set; }
    bool HasTenant => TenantId.HasValue;
}
