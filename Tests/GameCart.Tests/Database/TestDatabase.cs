using GameCart.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace GameCart.Tests.Database;

public sealed class TestDatabase : IAsyncDisposable
{
    private readonly SqliteConnection _connection;

    public GameCartContext Context { get; }

    private TestDatabase(
        SqliteConnection connection,
        GameCartContext context)
    {
        _connection = connection;
        Context = context;
    }

    public static async Task<TestDatabase> CreateAsync()
    {
        // Create an in-memory SQLite connection
        var connection = new SqliteConnection(
            "Data Source=:memory:");

        await connection.OpenAsync();

        // Configure EF Core to use SQLite
        var options = new DbContextOptionsBuilder<GameCartContext>()
            .UseSqlite(connection)
            .Options;

        // Create GameCartContext
        var context = new GameCartContext(options);

        // Create database tables
        await context.Database.EnsureCreatedAsync();

        return new TestDatabase(connection, context);
    }

    public async ValueTask DisposeAsync()
    {
        await Context.DisposeAsync();
        await _connection.DisposeAsync();
    }
}