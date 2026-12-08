using Microsoft.EntityFrameworkCore.Storage;
using Repositories;

namespace web_api.Tests.Integration;

public abstract class IntegrationTestBase : IDisposable
{
    protected readonly MyStorDBContext _context;
    private readonly IDbContextTransaction _transaction;

    protected IntegrationTestBase(DatabaseFixture fixture)
    {
        _context = fixture.CreateContext();
        _transaction = _context.Database.BeginTransaction();
    }

    protected async Task SaveSeedAsync(params object[] entities)
    {
        _context.AddRange(entities);
        await _context.SaveChangesAsync();
        _context.ChangeTracker.Clear();
    }

    public void Dispose()
    {
        _transaction.Dispose();
        _context.Dispose();
    }
}
