using DryCleaner.Application.Contracts.DTOs.Order;

namespace DryCleaner.Application.Contracts.Nats;

/// <summary>
/// ќдин ответ генератора на запрос потока заказов через NATS
/// </summary>
public sealed record OrderStreamResponse(List<OrderCreateUpdateDto> Orders, bool IsFinal)
{
    /// <summary>
    /// “ема дл€ запроса заказов
    /// </summary>
    public const string Subject = "drycleaner.orders.stream";
}