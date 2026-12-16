using System.Text.Json;
using Confluent.Kafka;
using FoodDelivery.Application.Contracts.Orders;

namespace FoodDelivery.Infrastructure.Kafka;

/// <summary>
/// Восстанавливает контракт заказа из сообщения Kafka
/// </summary>
public sealed class OrderRequestDeserializer : IDeserializer<OrderRequest>
{
    /// <inheritdoc/>
    public OrderRequest Deserialize(ReadOnlySpan<byte> data, bool isNull, SerializationContext context)
    {
        if (isNull)
        {
            throw new JsonException("Сообщение не содержит заказ.");
        }

        return JsonSerializer.Deserialize<OrderRequest>(data)
            ?? throw new JsonException("Сообщение не содержит заказ.");
    }
}
