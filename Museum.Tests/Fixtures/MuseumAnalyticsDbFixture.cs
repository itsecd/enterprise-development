using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Museum.Infrastructure.Data;
using Museum.Infrastructure.Services;

namespace Museum.Tests.Fixtures;

/// <summary>
/// Предоставляет аналитическим тестам отдельную SQLite базу данных.
/// </summary>
public sealed class MuseumAnalyticsDbFixture : IDisposable
{
    private readonly SqliteConnection _connection = new("Data Source=:memory:");
    private readonly MuseumDbContext _context;

    /// <summary>Аналитический сервис с подготовленными данными.</summary>
    public MuseumAnalyticsService AnalyticsService { get; }

    /// <summary>Создаёт базу и заполняет её данными из конфигурации EF Core.</summary>
    public MuseumAnalyticsDbFixture()
    {
        _connection.Open();
        var options = new DbContextOptionsBuilder<MuseumDbContext>()
            .UseSqlite(_connection)
            .Options;
        _context = new MuseumDbContext(options);
        _context.Database.EnsureCreated();
        AnalyticsService = new MuseumAnalyticsService(_context);
    }

    /// <summary>Освобождает тестовую базу данных.</summary>
    public void Dispose()
    {
        _context.Dispose();
        _connection.Dispose();
    }
}
