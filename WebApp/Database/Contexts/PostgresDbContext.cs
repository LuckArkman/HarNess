using Database.Entities;
using Database.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Database.Contexts;

public class PostgresDbContext : DbContext
{
    private readonly ITenantContext? _tenantContext;

    // Recebe o ITenantContext via Injeção de Dependência
    public PostgresDbContext(DbContextOptions<PostgresDbContext> options, ITenantContext? tenantContext = null) 
        : base(options)
    {
        _tenantContext = tenantContext;
    }

    public DbSet<Tenant> Tenants => Set<Tenant>();
    public DbSet<User> Users => Set<User>();
    public DbSet<UserProfile> UserProfiles => Set<UserProfile>();
    public DbSet<ConversationHistory> ConversationHistories => Set<ConversationHistory>();
    public DbSet<Skill> Skills => Set<Skill>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Aplica o filtro global de consulta (WHERE TenantId = X) automaticamente em todas as entidades com ITenantEntity
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (typeof(ITenantEntity).IsAssignableFrom(entityType.ClrType))
            {
                var method = typeof(PostgresDbContext)
                    .GetMethod(nameof(SetGlobalTenantFilter), System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!
                    .MakeGenericMethod(entityType.ClrType);

                method.Invoke(this, new object[] { modelBuilder });
            }
        }
    }

    private void SetGlobalTenantFilter<TEntity>(ModelBuilder modelBuilder) where TEntity : class, ITenantEntity
    {
        modelBuilder.Entity<TEntity>().HasQueryFilter(e => e.TenantId == (_tenantContext != null && _tenantContext.TenantId.HasValue ? _tenantContext.TenantId.Value : Guid.Empty));
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        // ATRIBUIÇÃO AUTOMÁTICA: Define o TenantId do contexto atual em qualquer entidade adicionada sem a necessidade de passar manualmente
        if (_tenantContext?.TenantId != null)
        {
            foreach (var entry in ChangeTracker.Entries<ITenantEntity>())
            {
                if (entry.State == EntityState.Added && entry.Entity.TenantId == Guid.Empty)
                {
                    entry.Entity.TenantId = _tenantContext.TenantId.Value;
                }
            }
        }

        return base.SaveChangesAsync(cancellationToken);
    }
}