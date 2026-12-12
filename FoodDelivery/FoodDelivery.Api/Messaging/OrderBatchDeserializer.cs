using System.Text.Json;
using FoodDelivery.Contracts.Dtos;

namespace FoodDelivery.Api.Messaging;

/// <summary>
/// Десериализует полученные из NATS контракты
/// </summary>
public static class OrderBatchDeserializer
{
    private static readonly JsonSerializerOptions _options =
        new(JsonSerializerDefaults.Web);

    /// <summary>
    /// Преобразует JSON в список контрактов заказов
    /// </summary>
    public static List<CreateOrderDto> Deserialize(
        string payload)
    {
        return JsonSerializer
            .Deserialize<List<CreateOrderDto>>(
                payload,
                _options)
            ?? throw new JsonException(
                "Не удалось десериализовать пачку заказов");
    }
}