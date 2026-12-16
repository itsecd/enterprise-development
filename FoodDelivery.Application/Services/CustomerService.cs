using FoodDelivery.Application.Contracts.Dto;
using FoodDelivery.Application.Contracts.Interfaces;
using FoodDelivery.Application.Mapping;
using FoodDelivery.Domain.Interfaces;
using FoodDelivery.Domain.Model;

namespace FoodDelivery.Application.Services;

/// <summary>
/// Служба для CRUD-операций над клиентами
/// </summary>
public class CustomerService(
    IRepository<Customer, int> customerRepository,
    IRepository<Order, int> orderRepository) : ICustomerService
{
    /// <summary>
    /// Создание новой записи
    /// </summary>
    public async Task<CustomerDto> Create(CustomerCreateUpdateDto dto)
    {
        var customer = new Customer
        {
            FullName = dto.FullName,
            PhoneNumber = dto.PhoneNumber,
            Address = dto.Address
        };

        var created = await customerRepository.Create(customer);
        return created.ToDto();
    }

    /// <summary>
    /// Получение записи по идентификатору
    /// </summary>
    public async Task<CustomerDto?> Get(int dtoId)
    {
        var customer = await customerRepository.Read(dtoId);
        return customer?.ToDto();
    }

    /// <summary>
    /// Получение списка всех записей
    /// </summary>
    public async Task<IList<CustomerDto>> GetAll()
    {
        var customers = await customerRepository.ReadAll();
        return [.. customers.Select(customer => customer.ToDto())];
    }

    /// <summary>
    /// Обновление существующей записи
    /// </summary>
    public async Task<CustomerDto> Update(CustomerCreateUpdateDto dto, int dtoId)
    {
        var existing = await customerRepository.Read(dtoId)
            ?? throw new KeyNotFoundException($"Клиент с идентификатором {dtoId} не найден");

        existing.FullName = dto.FullName;
        existing.PhoneNumber = dto.PhoneNumber;
        existing.Address = dto.Address;

        var updated = await customerRepository.Update(existing);
        return updated.ToDto();
    }

    /// <summary>
    /// Удаление записи по идентификатору
    /// </summary>
    public async Task<bool> Delete(int dtoId)
    {
        return await customerRepository.Delete(dtoId);
    }

    /// <summary>
    /// Получение списка заказов
    /// </summary>
    public async Task<IList<OrderDto>> GetOrders(int customerId)
    {
        var orders = await orderRepository.ReadAll();
        return [.. orders.Where(order => order.CustomerId == customerId).Select(order => order.ToDto())];
    }
}
