using FoodDelivery.Contracts.Dtos;
using FoodDelivery.Contracts.Interfaces;
using FoodDelivery.Domain.Entities;
using FoodDelivery.Domain.Interfaces;

namespace FoodDelivery.Application.Services;

/// <summary>
/// Управляет заказами на доставку еды и связанными с ними сущностями
/// </summary>
/// <param name="repository">Репозиторий заказов</param>
/// <param name="customerRepository">Репозиторий клиентов</param>
/// <param name="restaurantRepository">Репозиторий ресторанов</param>
/// <param name="courierRepository">Репозиторий курьеров</param>
public sealed class OrderService(
    IOrderRepository repository,
    ICustomerRepository customerRepository,
    IRestaurantRepository restaurantRepository,
    ICourierRepository courierRepository) : IOrderService
{
    /// <summary>
    /// Возвращает все заказы из хранилища
    /// </summary>
    /// <returns>Список заказов</returns>
    public async Task<IReadOnlyList<OrderDto>> GetAllAsync() =>
        (await repository.GetAllAsync()).Select(Map).ToList();

    /// <summary>
    /// Находит заказ по его идентификатору
    /// </summary>
    /// <param name="id">Идентификатор заказа</param>
    /// <returns>Данные заказа</returns>
    public async Task<OrderDto?> GetByIdAsync(int id) =>
        await repository.GetByIdAsync(id) is { } x ? Map(x) : null;

    /// <summary>
    /// Оформляет новый заказ и подставляет связанные сущности
    /// </summary>
    /// <param name="dto">Данные создаваемого заказа</param>
    /// <returns>Созданный заказ</returns>
    public async Task<OrderDto> CreateAsync(CreateOrderDto dto)
    {
        var customer = await customerRepository.GetByIdAsync(dto.CustomerId)
            ?? throw new ArgumentException("Клиент не найден");

        var restaurant = await restaurantRepository.GetByIdAsync(dto.RestaurantId)
            ?? throw new ArgumentException("Ресторан не найден");

        var courier = await GetCourierAsync(dto.CourierId);

        var entity = new Order
        {
            CustomerId = dto.CustomerId,
            RestaurantId = dto.RestaurantId,
            CourierId = courier?.Id,

            Customer = customer,
            Restaurant = restaurant,
            Courier = courier,

            DeliveryAddress = dto.DeliveryAddress,
            OrderTime = dto.OrderTime,
            DeliveryTime = dto.DeliveryTime,
            TotalAmount = dto.TotalAmount,

            Status = dto.Status,
            PaymentMethod = dto.PaymentMethod,
            Comment = dto.Comment
        };

        await repository.AddAsync(entity);

        return Map(entity);
    }

    /// <summary>
    /// Обновляет параметры существующего заказа
    /// </summary>
    /// <param name="id">Идентификатор заказа</param>
    /// <param name="dto">Новые данные заказа</param>
    /// <returns>Статус обновления заказа</returns>
    public async Task<bool> UpdateAsync(int id, CreateOrderDto dto)
    {
        var existing = await repository.GetByIdAsync(id);
        if (existing is null) return false;

        var customer = await customerRepository.GetByIdAsync(dto.CustomerId)
            ?? throw new ArgumentException("Клиент не найден");

        var restaurant = await restaurantRepository.GetByIdAsync(dto.RestaurantId)
            ?? throw new ArgumentException("Ресторан не найден");

        var courier = await GetCourierAsync(dto.CourierId);

        existing.CustomerId = dto.CustomerId;
        existing.Customer = customer;

        existing.RestaurantId = dto.RestaurantId;
        existing.Restaurant = restaurant;

        existing.CourierId = courier?.Id;
        existing.Courier = courier;

        existing.DeliveryAddress = dto.DeliveryAddress;
        existing.OrderTime = dto.OrderTime;
        existing.DeliveryTime = dto.DeliveryTime;
        existing.TotalAmount = dto.TotalAmount;

        existing.Status = dto.Status;
        existing.PaymentMethod = dto.PaymentMethod;
        existing.Comment = dto.Comment;

        await repository.UpdateAsync(existing);

        return true;
    }

    /// <summary>
    /// Удаляет заказ по идентификатору
    /// </summary>
    /// <param name="id">Идентификатор заказа</param>
    /// <returns>Статус удаления заказа</returns>
    public async Task<bool> DeleteAsync(int id)
    {
        var existing = await repository.GetByIdAsync(id);
        if (existing is null) return false;

        await repository.DeleteAsync(id);

        return true;
    }

    /// <summary>
    /// Находит назначенного курьера
    /// </summary>
    /// <param name="id">Идентификатор курьера</param>
    /// <returns>Назначенный курьер</returns>
    private async Task<Courier?> GetCourierAsync(int? id)
    {
        if (id is null or 0) return null;

        return await courierRepository.GetByIdAsync(id.Value)
            ?? throw new ArgumentException("Курьер не найден");
    }

    /// <summary>
    /// Формирует объект заказа из доменной сущности
    /// </summary>
    /// <param name="x">Доменная сущность заказа</param>
    /// <returns>Модель заказа для чтения</returns>
    private static OrderDto Map(Order x) =>
        new(
            x.Id,
            x.CustomerId,
            x.RestaurantId,
            x.CourierId,
            x.DeliveryAddress,
            x.OrderTime,
            x.DeliveryTime,
            x.TotalAmount,
            x.Status,
            x.PaymentMethod,
            x.Comment);
}