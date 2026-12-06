using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace DryCleaning.Infrastructure.EfCore;

/// <summary>
/// Фабрика контекста для инструментов времени проектирования (dotnet ef):
/// нужна, потому что проект с контекстом — библиотека классов без узла приложения
/// Используется при создании и применении миграций
/// </summary>
public sealed class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<CleaningDbContext>
{
    /// <summary>
    /// Создаёт контекст с провайдером MySQL. Строка подключения берётся
    /// из переменной окружения ConnectionStrings__cleaning-db — её же
    /// передаёт оркестратор Aspire серверу API; при отсутствии переменной
    /// выполняется ошибка с понятным сообщением
    /// </summary>
    /// <param name="args">Аргументы инструментов времени проектирования</param>
    public CleaningDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__cleaning-db");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Не задана строка подключения к MySQL: переменная окружения ConnectionStrings__cleaning-db отсутствует или пуста. "
                + "Запустите оркестратор Aspire либо задайте переменную, например: "
                + "export ConnectionStrings__cleaning-db='Server=127.0.0.1;Port=3306;Database=cleaning-db;User=root;Password=<пароль>'");
        }

        var options = new DbContextOptionsBuilder<CleaningDbContext>()
            .UseMySQL(connectionString)
            .Options;

        return new CleaningDbContext(options);
    }
}