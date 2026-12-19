using DryCleaner.Application.Contracts.DTOs.Order;

namespace DryCleaner.Application.Contracts.Nats;

/// <summary>
/// Один ответ генератора на запрос потока заказов через NATS
/// </summary>
public sealed record OrderStreamResponse(List<OrderCreateUpdateDto> Orders, bool IsFinal)
{
    /// <summary>
    /// Тема для запроса заказов
    /// </summary>
    public const string Subject = "drycleaner.orders.stream";
}