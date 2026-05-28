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

        return new TestDbContextScope(context, connection, options);
    }
}

public sealed class TestDbContextScope : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly DbContextOptions<PromotoresContext> _options;

    public TestDbContextScope(
        PromotoresContext context,
        SqliteConnection connection,
        DbContextOptions<PromotoresContext> options)
    {
        Context = context;
        _connection = connection;
        _options = options;
    }

    public PromotoresContext Context { get; }

    public PromotoresContext CreateContext()
    {
        return new PromotoresContext(_options);
    }

    public void Dispose()
    {
        Context.Dispose();
        _connection.Dispose();
    }
}
