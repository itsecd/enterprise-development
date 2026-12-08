using System.Text.Json;
using Confluent.Kafka;
using EnterpriseDevelopment.Contracts.DTOs.Orders;
using EnterpriseDevelopment.Generator.Options;
using Microsoft.Extensions.Options;

namespace EnterpriseDevelopment.Generator.Services;

/// <summary>
/// Ожидает первый пригодный снимок каталога, опубликованный после начала чтения
/// </summary>
/// <param name="consumer">Клиент Kafka, управляемый контейнером зависимостей</param>
/// <param name="options">Настройки ожидания каталога</param>
/// <param name="logger">Журнал чтения каталога</param>
public class KafkaCatalogReader(
    IConsumer<Ignore, string> consumer,
    IOptions<CatalogSubscriptionOptions> options,
    ILogger<KafkaCatalogReader> logger)
{
    private static readonly JsonSerializerOptions CatalogJsonOptions = new()
    {
        RespectRequiredConstructorParameters = true
    };

    /// <summary>
    /// Читает каталог с ограничением времени ожидания
    /// </summary>
    /// <param name="cancellationToken">Токен отмены чтения каталога</param>
    /// <returns>Пригодный каталог или null при истечении времени ожидания</returns>
    public async Task<GenerationCatalogDto?> ReadAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var settings = options.Value;
        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(TimeSpan.FromSeconds(settings.WaitTimeoutSeconds));

        try
        {
            consumer.Subscribe(settings.Topic);
            while (true)
            {
                ConsumeResult<Ignore, string> result;
                try
                {
                    result = consumer.Consume(timeout.Token);
                }
                catch (ConsumeException exception) when (!exception.Error.IsFatal && exception.Error.Code is
                    ErrorCode.UnknownTopicOrPart or ErrorCode.Local_UnknownTopic or ErrorCode.LeaderNotAvailable or
                    ErrorCode.Local_Transport or ErrorCode.Local_AllBrokersDown or ErrorCode.Local_TimedOut)
                {
                    logger.LogWarning("Временная ошибка чтения каталога, код {ErrorCode}", exception.Error.Code);
                    await Task.Delay(settings.RetryDelayMilliseconds, timeout.Token);
                    continue;
                }

                try
                {
                    if (result.Message?.Value is { } json &&
                        JsonSerializer.Deserialize<GenerationCatalogDto>(json, CatalogJsonOptions) is { } catalog &&
                        IsUsable(catalog))
                    {
                        logger.LogInformation("Получен актуальный каталог из Kafka, позиция {Position}",
                            result.TopicPartitionOffset);
                        return catalog;
                    }

                    logger.LogWarning("Пропущен пустой или неполный каталог, позиция {Position}",
                        result.TopicPartitionOffset);
                }
                catch (JsonException exception)
                {
                    logger.LogWarning(exception, "Пропущен некорректный JSON каталога, позиция {Position}",
                        result.TopicPartitionOffset);
                }
            }
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            logger.LogWarning("Каталог не получен за {Seconds} секунд", settings.WaitTimeoutSeconds);
            return null;
        }
        finally
        {
            try
            {
                consumer.Close();
            }
            catch (KafkaException exception)
            {
                logger.LogWarning(exception, "Не удалось штатно закрыть consumer каталога");
            }
        }
    }

    private static bool IsUsable(GenerationCatalogDto catalog)
    {
        if (catalog.Clients is not { Count: > 0 } || catalog.Clients.Any(client => client is null) ||
            catalog.Restaurants is not { Count: > 0 } || catalog.Restaurants.Any(restaurant => restaurant is null) ||
            catalog.Dishes is not { Count: > 0 } || catalog.Dishes.Any(dish => dish is null))
        {
            return false;
        }

        var restaurantIds = catalog.Restaurants.Select(restaurant => restaurant.Id).ToHashSet();
        return catalog.Dishes.Any(dish => restaurantIds.Contains(dish.RestaurantId));
    }
}
