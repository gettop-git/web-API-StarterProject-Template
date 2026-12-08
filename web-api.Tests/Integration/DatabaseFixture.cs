using Microsoft.EntityFrameworkCore;
using Repositories;

namespace web_api.Tests.Integration;

public class DatabaseFixture : IDisposable
{
    private const string ConnectionString =
        "Data Source=localhost;Initial Catalog=MyStorDB_Tests;Integrated Security=True;Trust Server Certificate=True";

    public DatabaseFixture()
    {
        using var context = CreateContext();
        context.Database.EnsureDeleted();
        context.Database.EnsureCreated();
    }

    public MyStorDBContext CreateContext() =>
        new(new DbContextOptionsBuilder<MyStorDBContext>().UseSqlServer(ConnectionString).Options);

    public void Dispose()
    {
        using var context = CreateContext();
        context.Database.EnsureDeleted();
    }
}

[CollectionDefinition(Name)]
public class DatabaseCollection : ICollectionFixture<DatabaseFixture>
{
    public const string Name = "Database";
}
