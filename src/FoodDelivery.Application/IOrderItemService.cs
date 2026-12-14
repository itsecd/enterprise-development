using FoodDelivery.Contracts;

namespace FoodDelivery.Application;

public interface IOrderItemService
{
    Task<IReadOnlyList<OrderItemDto>> GetAllAsync(CancellationToken cancellationToken);

    Task<OrderItemDto> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<OrderItemDto> CreateAsync(OrderItemDto dto, CancellationToken cancellationToken);

    Task UpdateAsync(int id, OrderItemDto dto, CancellationToken cancellationToken);

    Task DeleteAsync(int id, CancellationToken cancellationToken);
}
