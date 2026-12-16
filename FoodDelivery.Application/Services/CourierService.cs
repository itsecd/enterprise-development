using FoodDelivery.Application.Contracts.Dto;
using FoodDelivery.Application.Contracts.Interfaces;
using FoodDelivery.Application.Mapping;
using FoodDelivery.Domain.Interfaces;
using FoodDelivery.Domain.Model;

namespace FoodDelivery.Application.Services;

/// <summary>
/// Служба для CRUD-операций над курьерами
/// </summary>
public class CourierService(
    IRepository<Courier, int> courierRepository,
    IRepository<Order, int> orderRepository) : ICourierService
{
    /// <summary>
    /// Создание новой записи
    /// </summary>
    public async Task<CourierDto> Create(CourierCreateUpdateDto dto)
    {
        var courier = new Courier
        {
            FullName = dto.FullName,
            PhoneNumber = dto.PhoneNumber,
            Transport = dto.Transport
        };

        var created = await courierRepository.Create(courier);
        return created.ToDto();
    }

    /// <summary>
    /// Получение записи по идентификатору
    /// </summary>
    public async Task<CourierDto?> Get(int dtoId)
    {
        var courier = await courierRepository.Read(dtoId);
        return courier?.ToDto();
    }

    /// <summary>
    /// Получение списка всех записей
    /// </summary>
    public async Task<IList<CourierDto>> GetAll()
    {
        var couriers = await courierRepository.ReadAll();
        return [.. couriers.Select(courier => courier.ToDto())];
    }

    /// <summary>
    /// Обновление существующей записи
    /// </summary>
    public async Task<CourierDto> Update(CourierCreateUpdateDto dto, int dtoId)
    {
        var existing = await courierRepository.Read(dtoId)
            ?? throw new KeyNotFoundException($"Курьер с идентификатором {dtoId} не найден");

        existing.FullName = dto.FullName;
        existing.PhoneNumber = dto.PhoneNumber;
        existing.Transport = dto.Transport;

        var updated = await courierRepository.Update(existing);
        return updated.ToDto();
    }

    /// <summary>
    /// Удаление записи по идентификатору
    /// </summary>
    public async Task<bool> Delete(int dtoId)
    {
        return await courierRepository.Delete(dtoId);
    }

    /// <summary>
    /// Получение списка заказов
    /// </summary>
    public async Task<IList<OrderDto>> GetOrders(int courierId)
    {
        var orders = await orderRepository.ReadAll();
        return [.. orders.Where(order => order.CourierId == courierId).Select(order => order.ToDto())];
    }
}
