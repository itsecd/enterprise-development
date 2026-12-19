using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using AutoService.Contracts.Dto;
using AutoService.Contracts.Exceptions;
using AutoService.Contracts.Interfaces;
using AutoService.Contracts.Messaging;
using Microsoft.Extensions.Logging;

namespace AutoService.Infrastructure.Nats;

/// <summary>
/// Разбирает сообщение с заказом, проверяет его и сохраняет через сервис заказов
/// </summary>
/// <param name="orders">Сервис заказов</param>
/// <param name="logger">Логгер</param>
public class OrderMessageHandler(IOrderService orders, ILogger<OrderMessageHandler> logger)
{
    /// <summary>
    /// Обрабатывает одно сообщение
    /// </summary>
    /// <param name="payload">Тело сообщения: заказ в JSON</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns>Сохранён заказ или отклонён</returns>
    public async Task<OrderMessageResult> HandleAsync(byte[] payload, CancellationToken cancellationToken)
    {
        OrderEditDto? order;
        try
        {
            order = JsonSerializer.Deserialize<OrderEditDto>(payload, OrderMessaging.SerializerOptions);
        }
        catch (JsonException exception)
        {
            logger.LogWarning(exception, "Сообщение из NATS не удалось разобрать как заказ");
            return OrderMessageResult.Rejected;
        }

        if (order is null)
        {
            logger.LogWarning("Сообщение из NATS пустое");
            return OrderMessageResult.Rejected;
        }

        // Атрибуты DTO здесь не проверяет ASP.NET, поэтому проверяем вручную
        List<ValidationResult> errors = [];
        if (!Validator.TryValidateObject(order, new ValidationContext(order), errors, validateAllProperties: true))
        {
            logger.LogWarning("Заказ из NATS не прошёл проверку: {Errors}",
                string.Join("; ", errors.Select(error => error.ErrorMessage)));
            return OrderMessageResult.Rejected;
        }

        try
        {
            var created = await orders.CreateAsync(order, cancellationToken);
            logger.LogInformation("Сохранён заказ {OrderId} из NATS", created.Id);
            return OrderMessageResult.Saved;
        }
        catch (BusinessRuleException exception)
        {
            logger.LogWarning("Заказ из NATS отклонён: {Reason}", exception.Message);
            return OrderMessageResult.Rejected;
        }
    }
}
