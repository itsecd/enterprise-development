using Confluent.Kafka;

namespace EnterpriseDevelopment.Generator.Services;

/// <summary>
/// Выполняет один цикл генерации и отправки заказов после получения каталога
/// </summary>
/// <param name="catalogReader">Служба чтения каталога</param>
/// <param name="generator">Генератор заказов</param>
/// <param name="producer">Служба отправки заказов</param>
/// <param name="logger">Журнал генерации заказов</param>
public class OrderGenerationWorker(
    KafkaCatalogReader catalogReader,
    OrderGenerator generator,
    KafkaOrderProducer producer,
    ILogger<OrderGenerationWorker> logger) : BackgroundService
{
    /// <inheritdoc />
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var sentOrders = 0;
        var sentBatches = 0;

        try
        {
            var catalog = await catalogReader.ReadAsync(stoppingToken);
            if (catalog is null)
            {
                return;
            }

            logger.LogInformation("Начата генерация заказов по актуальному каталогу");
            await foreach (var batch in generator.GenerateBatchesAsync(
                catalog.Clients, catalog.Restaurants, catalog.Dishes, stoppingToken))
            {
                foreach (var order in batch)
                {
                    await producer.ProduceAsync(order, stoppingToken);
                    sentOrders++;
                }

                logger.LogInformation("Отправлен пакет {BatchNumber}, заказов {Orders}", ++sentBatches, batch.Count);
            }

            logger.LogInformation("Генерация завершена, отправлено заказов {Orders}", sentOrders);
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            logger.LogInformation("Генерация отменена, отправлено заказов {Orders}", sentOrders);
        }
        catch (KafkaException exception)
        {
            logger.LogError(exception, "Цикл генерации остановлен из-за ошибки Kafka, отправлено заказов {Orders}",
                sentOrders);
            throw;
        }
    }
}
