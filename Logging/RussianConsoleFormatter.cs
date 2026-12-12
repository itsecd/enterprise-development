using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Logging.Console;

namespace CarWash.Logging;

/// <summary>
/// Русский формат консоли для сервера, генератора и оркестратора.
/// Исходные события и исключения остаются доступны остальным поставщикам журналов.
/// </summary>
internal sealed class RussianConsoleFormatter() : ConsoleFormatter("ru")
{
    /// <summary>
    /// В консоли выводим сообщения приложения, предупреждения и ошибки библиотек.
    /// </summary>
    public static void Configure(ILoggingBuilder logging)
    {
        logging.AddConsole(options => options.FormatterName = "ru")
            .AddConsoleFormatter<RussianConsoleFormatter, ConsoleFormatterOptions>()
            .AddFilter<ConsoleLoggerProvider>("Microsoft.AspNetCore", LogLevel.Warning)
            .AddFilter<ConsoleLoggerProvider>("Microsoft.EntityFrameworkCore", LogLevel.Warning);
    }

    /// <inheritdoc />
    public override void Write<TState>(in LogEntry<TState> logEntry, IExternalScopeProvider? scopeProvider,
        TextWriter textWriter)
    {
        var level = logEntry.LogLevel switch
        {
            LogLevel.Trace => "Трассировка",
            LogLevel.Debug => "Отладка",
            LogLevel.Information => "Информация",
            LogLevel.Warning => "Предупреждение",
            LogLevel.Error => "Ошибка",
            LogLevel.Critical => "Критическая ошибка",
            _ => "Сообщение"
        };
        var message = logEntry.Formatter(logEntry.State, logEntry.Exception);
        if (logEntry.State is IReadOnlyList<KeyValuePair<string, object?>> { Count: > 0 } fields)
        {
            var value = fields[0].Value;
            message = (fields[^1].Value as string) switch
            {
                "Application started. Press Ctrl+C to shut down." => "Приложение запущено. Для остановки нажмите Ctrl+C.",
                "Application is shutting down..." => "Приложение завершает работу.",
                "Hosting environment: {EnvName}" => value switch
                {
                    "Development" => "Среда запуска: разработка",
                    "Staging" => "Среда запуска: предварительное тестирование",
                    "Production" => "Среда запуска: эксплуатация",
                    _ => $"Среда запуска: {value}"
                },
                "Content root path: {ContentRoot}" => $"Рабочая папка: {value}",
                "Now listening on: {address}" => $"Адрес сервера: {value}",
                "Aspire AppHost version: {Version}" => $"Версия Aspire AppHost: {value}",
                "Distributed application starting." => "Запуск сервисов автомойки.",
                "Application host directory is: {AppHostDirectory}" => $"Папка оркестратора: {value}",
                "Now listening on: {DashboardUrl}" => $"Адрес панели Aspire: {value}",
                "Login to the dashboard at {LoginUrl}" => $"Вход в панель Aspire: {value}",
                "Distributed application started. Press Ctrl+C to shut down." => "Сервисы запущены. Для остановки нажмите Ctrl+C.",
                "Published manifest to: {ManifestPath}" => $"Конфигурация Aspire сохранена: {value}",
                _ => message
            };
        }

        if (logEntry.Category == "Aspire.Confluent.Kafka")
        {
            if (message.Contains("Connection refused", StringComparison.OrdinalIgnoreCase))
                message = "Kafka: брокер отклонил подключение. Клиент повторит попытку.";
            else if (message.Contains("brokers are down", StringComparison.OrdinalIgnoreCase))
                message = "Kafka: нет доступных брокеров. Ожидается восстановление связи.";
            else if (message.Contains("Coordinator load in progress", StringComparison.OrdinalIgnoreCase))
                message = "Kafka: координатор ещё загружается. Клиент повторит запрос.";
            else if (message.Contains("Coordinator not available", StringComparison.OrdinalIgnoreCase))
                message = "Kafka: координатор пока недоступен. Клиент повторит запрос.";
        }
        if (logEntry.Category == "Microsoft.EntityFrameworkCore.Database.Command" && logEntry.EventId.Id == 20102)
        {
            var sqlStart = message.IndexOf('\n');
            var heading = sqlStart < 0 ? message : message[..sqlStart];
            message = heading.Replace("Failed executing DbCommand", "Не удалось выполнить команду PostgreSQL")
                .Replace("Parameters=", "Параметры=").Replace("CommandType=", "Тип команды=")
                .Replace("CommandTimeout=", "Время ожидания (с)=") + message[heading.Length..];
        }

        textWriter.WriteLine($"[{level}] {message}");
        if (logEntry.Exception is JsonException json)
            textWriter.WriteLine($"Неверный JSON. Путь: {json.Path}, строка: {json.LineNumber}, позиция: {json.BytePositionInLine}.");
        else if (logEntry.Exception is HttpRequestException http)
            textWriter.WriteLine(http.StatusCode is { } status
                ? $"Сервер вернул код HTTP {(int)status}."
                : $"Не удалось выполнить запрос к серверу. Код ошибки: {http.HttpRequestError}.");
        else if (logEntry.Exception is not null)
            textWriter.WriteLine(logEntry.Exception);
    }
}
