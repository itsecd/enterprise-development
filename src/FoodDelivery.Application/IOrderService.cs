using FoodDelivery.Contracts;

namespace FoodDelivery.Application;

public interface IOrderService
{
    Task<IReadOnlyList<OrderDto>> GetAllAsync(CancellationToken cancellationToken);

    Task<OrderDto> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<OrderDto> CreateAsync(OrderCreateUpdateDto dto, CancellationToken cancellationToken);

    Task UpdateAsync(int id, OrderCreateUpdateDto dto, CancellationToken cancellationToken);

    Task DeleteAsync(int id, CancellationToken cancellationToken);
}
