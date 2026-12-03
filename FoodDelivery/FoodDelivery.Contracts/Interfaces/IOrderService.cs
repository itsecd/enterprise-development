using FoodDelivery.Contracts.Dtos;

namespace FoodDelivery.Contracts.Interfaces;

/// <summary>
/// Интерфейс сервиса управления заказами
/// </summary>
public interface IOrderService : ICrudService<OrderDto, CreateOrderDto>;