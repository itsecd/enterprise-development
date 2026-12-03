using EnterpriseDevelopment.Domain;

namespace EnterpriseDevelopment.Application.Tests;

/// <summary>
/// Фикстура для создания независимого тестового окружения
/// </summary>
public sealed class TestRepositoriesFixture
{
    /// <summary>
    /// Создаёт отдельный набор репозиториев и тестовых данных
    /// </summary>
    /// <param name="seeder">Генератор начальных данных</param>
    /// <returns>Независимое тестовое окружение</returns>
    public TestRepositories CreateRepositories(DataSeeder? seeder = null)
    {
        return new TestRepositories(seeder);
    }
}
