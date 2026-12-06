using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using FoodDelivery.Application.Contracts.DTOs;
using FoodDelivery.Application.Contracts.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace FoodDelivery.Infrastructure.RabbitMq;

/// <summary>
/// Принимает заказы из очереди RabbitMQ, передаёт их прикладному сервису и подтверждает обработку после сохранения
/// </summary>
/// <param name="connection">Подключение к брокеру RabbitMQ</param>
/// <param name="scopeFactory">Фабрика областей зависимостей для обработки сообщений</param>
/// <param name="configuration">Конфигурация очереди для получения заказов</param>
/// <param name="logger">Журнал получателя сообщений</param>
public sealed class RabbitMqOrderConsumer(
    IConnection connection,
    IServiceScopeFactory scopeFactory,
    IConfiguration configuration,
    ILogger<RabbitMqOrderConsumer> logger) : BackgroundService
{
    private readonly string _queueName = configuration["RabbitMQ:QueueName"]
        ?? throw new InvalidOperationException("Требуется настройка RabbitMQ:QueueName");

    /// <inheritdoc />
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await using var channel = await connection.CreateChannelAsync(
            cancellationToken: stoppingToken);

        await channel.QueueDeclareAsync(
            queue: _queueName,
            durable: true,
            exclusive: false,
            autoDelete: false,
            cancellationToken: stoppingToken);

        await channel.BasicQosAsync(
            prefetchSize: 0,
            prefetchCount: 1,
            global: false,
            cancellationToken: stoppingToken);

        var consumer = new AsyncEventingBasicConsumer(channel);
        consumer.ReceivedAsync += (_, delivery) => ReceiveAsync(channel, delivery);

        await channel.BasicConsumeAsync(
            queue: _queueName,
            autoAck: false,
            consumer: consumer,
            cancellationToken: stoppingToken);

        logger.LogInformation(
            "Начат приём заказов из очереди {QueueName}",
            _queueName);

        try
        {
            await Task.Delay(Timeout.InfiniteTimeSpan, stoppingToken);
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            logger.LogInformation("Приём заказов из очереди {QueueName} остановлен", _queueName);
        }
    }

    /// <summary>
    /// Десериализует полученный заказ, сохраняет его и отправляет брокеру подтверждение обработки или отклонение.
    /// </summary>
    /// <param name="channel">Канал RabbitMQ, по которому доставлено сообщение</param>
    /// <param name="delivery">Данные доставки, включая тело сообщения и идентификатор доставки</param>
    /// <returns>Задача обработки сообщения</returns>
    private async Task ReceiveAsync(IChannel channel, BasicDeliverEventArgs delivery)
    {
        var cancellationToken = delivery.CancellationToken;
        OrderDto savedOrder;

        try
        {
            var order = JsonSerializer.Deserialize<GeneratedOrderDto>(delivery.Body.Span)
                ?? throw new JsonException("Пустой контракт заказа");

            await using var scope = scopeFactory.CreateAsyncScope();

            var orderService = scope.ServiceProvider.GetRequiredService<IOrderService>();

            savedOrder = await orderService.CreateGeneratedAsync(
                order,
                cancellationToken);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            return;
        }
        catch (Exception exception) when (exception is JsonException or ValidationException)
        {
            logger.LogWarning(exception, "Отклонён невалидный контракт заказа");

            await channel.BasicNackAsync(
                delivery.DeliveryTag,
                multiple: false,
                requeue: false,
                cancellationToken: cancellationToken);

            return;
        }
        catch (Exception exception)
        {
            var requeue = !delivery.Redelivered;

            logger.LogError(
                exception,
                "Ошибка сохранения заказа. Возврат в очередь: {Requeue}",
                requeue);

            await channel.BasicNackAsync(
                delivery.DeliveryTag,
                multiple: false,
                requeue: requeue,
                cancellationToken: cancellationToken);

            return;
        }

        await channel.BasicAckAsync(
            delivery.DeliveryTag,
            multiple: false,
            cancellationToken: cancellationToken);

        logger.LogInformation(
            "Сохранён заказ {OrderId}, позиций: {ItemCount}",
            savedOrder.Id,
            savedOrder.Items.Count);
    }
}