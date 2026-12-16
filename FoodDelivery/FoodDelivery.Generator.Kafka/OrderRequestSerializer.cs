using System.Text.Json;
using Confluent.Kafka;
using FoodDelivery.Application.Contracts.Orders;

namespace FoodDelivery.Generator.Kafka;

/// <summary>
/// Сериализует контракт заказа в JSON
/// </summary>
internal sealed class OrderRequestSerializer : ISerializer<OrderRequest>
{
    /// <inheritdoc/>
    public byte[] Serialize(OrderRequest data, SerializationContext context) => JsonSerializer.SerializeToUtf8Bytes(data);
}
