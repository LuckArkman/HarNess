using Database.Contexts;
using Repositories.Interfaces;

namespace Repositories.Implementations;

public class UnitOfWork : IUnitOfWork
{
    private readonly PostgresDbContext _context;
    private IUserRepository? _users;

    public UnitOfWork(PostgresDbContext context)
    {
        _context = context;
    }

    // Lazy initialization do repositório de usuários
    public IUserRepository Users => _users ??= new UserRepository(_context);

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}