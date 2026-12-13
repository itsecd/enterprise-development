using AutoService.Contracts;

namespace AutoService.Application;

/// <summary>Операции с заказами.</summary>
public interface IOrderService : ICrudService<OrderInput, OrderInput, OrderResponse>
{
}
