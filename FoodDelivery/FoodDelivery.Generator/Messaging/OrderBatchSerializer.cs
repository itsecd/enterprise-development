using System.Text.Json;
using FoodDelivery.Contracts.Dtos;

namespace FoodDelivery.Generator.Messaging;

/// <summary>
/// Сериализует пачки контрактов заказов
/// </summary>
public static class OrderBatchSerializer
{
    private static readonly JsonSerializerOptions _options =
        new(JsonSerializerDefaults.Web);

    /// <summary>
    /// Преобразует список заказов в JSON
    /// </summary>
    public static string Serialize(
        IReadOnlyList<CreateOrderDto> orders)
    {
        return JsonSerializer.Serialize(orders, _options);
    }
}