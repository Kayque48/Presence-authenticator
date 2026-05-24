using ControlePromotores.Api.BD;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace ControlePromotores.Api.Tests.TestSupport;

public static class TestDbContextFactory
{
    public static TestDbContextScope Create()
    {
        var connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();

        var options = new DbContextOptionsBuilder<PromotoresContext>()
            .UseSqlite(connection)
            .Options;

        var context = new PromotoresContext(options);
        context.Database.EnsureCreated();

        return new TestDbContextScope(context, connection);
    }
}

public sealed class TestDbContextScope : IDisposable
{
    private readonly SqliteConnection _connection;

    public TestDbContextScope(PromotoresContext context, SqliteConnection connection)
    {
        Context = context;
        _connection = connection;
    }

    public PromotoresContext Context { get; }

    public void Dispose()
    {
        Context.Dispose();
        _connection.Dispose();
    }
}
