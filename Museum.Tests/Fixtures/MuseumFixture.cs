using Museum.Domain.Data;

namespace Museum.Tests.Fixtures;

/// <summary>
/// Предоставляет общий контекст музея с тестовыми данными.
/// </summary>
public class MuseumFixture
{
    /// <summary>Созданный контекст тестовых данных.</summary>
    public MuseumContext Context { get; }

    /// <summary>Создаёт фиксированные тестовые данные.</summary>
    public MuseumFixture()
    {
        Context = DataSeeder.Seed();
    }
}