using System.Text;
using System.Text.Json;
using Bogus;
using DryCleaning.Contracts.Dtos;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;

namespace DryCleaning.Generator;

/// <summary>
/// Фоновый сервис генерации заказов химчистки и отправки их в RabbitMQ
/// </summary>
public class OrderGeneratorWorker(
    IConnection connection,
    ILogger<OrderGeneratorWorker> logger) : BackgroundService
{
    private const string QueueName = "orders-queue";

    /// <summary>
    /// Запускает фоновую генерацию тестовых заказов и их отправку в очередь RabbitMQ
    /// </summary>
    /// <param name="stoppingToken">Токен отмены для корректной остановки фоновой службы</param>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await using var channel = await connection.CreateChannelAsync(cancellationToken: stoppingToken);

        await channel.QueueDeclareAsync(
            queue: QueueName,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: null,
            cancellationToken: stoppingToken);

        var clothes = new[] { "Пальто", "Куртка", "Костюм", "Платье", "Свитер", "Пуховик", "Рубашка", "Дубленка" };

        var orderFaker = new Faker<OrderMessageDto>("ru")
            .CustomInstantiator(f => new OrderMessageDto(
                ClientId: f.Random.Int(1, 10),
                ClientName: f.Name.FullName(),
                ClientPhoneNumber: f.Phone.PhoneNumber("+79#########"),
                ItemId: f.Random.Int(1, 10),
                ItemName: $"{f.PickRandom(clothes)} ({f.Commerce.Color()})",
                AcceptDate: f.Date.Recent(30),
                ExeDays: f.Random.Int(1, 14),
                Status: f.Random.Int(0, 3)
            ));

        logger.LogInformation("Генератор заказов запущен и готов к отправке сообщений в {Queue}", QueueName);

        while (!stoppingToken.IsCancellationRequested)
        {
            var fakeOrder = orderFaker.Generate();
            var json = JsonSerializer.Serialize(fakeOrder);
            var body = Encoding.UTF8.GetBytes(json);

            await channel.BasicPublishAsync(
                exchange: string.Empty,
                routingKey: QueueName,
                body: body,
                cancellationToken: stoppingToken);

            logger.LogInformation(
                "Отправлен заказ в RabbitMQ: Клиент={ClientName} ({Phone}), Вещь={ItemName}, Срок={ExeDays} дн.",
                fakeOrder.ClientName, fakeOrder.ClientPhoneNumber, fakeOrder.ItemName, fakeOrder.ExeDays);

            await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
        }
    }
}
