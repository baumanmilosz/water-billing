using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using WaterBilling.Web.Data;

namespace WaterBilling.Tests;

/// <summary>
/// Każdy test w xUnit dostaje nową instancję klasy testowej, więc konstruktor tutaj = "setup
/// przed każdym testem", a Dispose() = "sprzątanie po każdym teście". Baza SQLite "w pamięci"
/// żyje tak długo, jak otwarte jest to konkretne połączenie — dlatego trzymamy je jako pole.
/// </summary>
public abstract class DatabaseTestBase : IDisposable
{
    private readonly SqliteConnection _connection;
    protected readonly ApplicationDbContext Db;

    protected DatabaseTestBase()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite(_connection)
            .Options;

        Db = new ApplicationDbContext(options);
        Db.Database.EnsureCreated();
    }

    public void Dispose()
    {
        Db.Dispose();
        _connection.Dispose();
    }
}
