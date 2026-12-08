using FoodDelivery.Contracts.Grpc;
using Google.Protobuf.WellKnownTypes;

namespace FoodDelivery.Contracts.Orders;

/// <summary>
/// Методы расширения для преобразования между <see cref="OrderCreateUpdateDto"/> и gRPC-сообщением <see cref="OrderContractRequest"/>.
/// </summary>
public static class OrderGrpcMappingExtensions
{
    /// <summary>
    /// Преобразует DTO заказа в gRPC-сообщение для потоковой отправки.
    /// </summary>
    /// <param name="dto">Контракт создания заказа.</param>
    /// <returns>Экземпляр <see cref="OrderContractRequest"/>.</returns>
    public static OrderContractRequest ToGrpcRequest(this OrderCreateUpdateDto dto)
    {
        var request = new OrderContractRequest
        {
            ClientId = dto.ClientId,
            RestaurantId = dto.RestaurantId,
            OrderDateTime = Timestamp.FromDateTime(DateTime.SpecifyKind(dto.OrderDateTime, DateTimeKind.Utc))
        };

        if (dto.DeliveryDateTime.HasValue)
        {
            request.DeliveryDateTime = Timestamp.FromDateTime(
                DateTime.SpecifyKind(dto.DeliveryDateTime.Value, DateTimeKind.Utc));
        }

        request.DishIds.AddRange(dto.DishIds);
        return request;
    }

    /// <summary>
    /// Преобразует входящее gRPC-сообщение в контракт <see cref="OrderCreateUpdateDto"/>.
    /// </summary>
    /// <param name="request">Входящее gRPC-сообщение заказа.</param>
    /// <returns>Экземпляр <see cref="OrderCreateUpdateDto"/>.</returns>
    public static OrderCreateUpdateDto ToDto(this OrderContractRequest request) => new(
        request.ClientId,
        request.RestaurantId,
        request.OrderDateTime.ToDateTime(),
        request.DeliveryDateTime is { Seconds: > 0 } delivery ? delivery.ToDateTime() : null,
        [.. request.DishIds]);
}