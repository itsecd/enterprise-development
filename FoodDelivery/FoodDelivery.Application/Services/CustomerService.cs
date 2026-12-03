using FoodDelivery.Contracts.Dtos;
using FoodDelivery.Contracts.Interfaces;
using FoodDelivery.Domain.Entities;
using FoodDelivery.Domain.Interfaces;

namespace FoodDelivery.Application.Services;

/// <summary>
/// Управляет клиентами и выполняет операции с записями
/// </summary>
/// <param name="repository">Репозиторий для доступа к данным клиентов</param>
public sealed class CustomerService(ICustomerRepository repository) : ICustomerService
{
    /// <summary>
    /// Возвращает список всех зарегистрированных клиентов
    /// </summary>
    /// <returns>Список клиентов</returns>
    public async Task<IReadOnlyList<CustomerDto>> GetAllAsync() =>
        (await repository.GetAllAsync()).Select(Map).ToList();

    /// <summary>
    /// Находит клиента по его идентификатору
    /// </summary>
    /// <param name="id">Идентификатор клиента</param>
    /// <returns>Данные клиента</returns>
    public async Task<CustomerDto?> GetByIdAsync(int id) =>
        await repository.GetByIdAsync(id) is { } x ? Map(x) : null;

    /// <summary>
    /// Добавляет нового клиента в хранилище
    /// </summary>
    /// <param name="dto">Данные нового клиента</param>
    /// <returns>Созданный клиент с присвоенным идентификатором</returns>
    public async Task<CustomerDto> CreateAsync(CreateCustomerDto dto)
    {
        var entity = new Customer { Name = dto.Name, Phone = dto.Phone, DeliveryAddress = dto.DeliveryAddress };
        await repository.AddAsync(entity);
        return Map(entity);
    }

    /// <summary>
    /// Обновляет данные существующего клиента
    /// </summary>
    /// <param name="id">Идентификатор клиента</param>
    /// <param name="dto">Обновлённые данные клиента</param>
    /// <returns>Статус нахождения и обновления клиента</returns>
    public async Task<bool> UpdateAsync(int id, CreateCustomerDto dto)
    {
        var existing = await repository.GetByIdAsync(id);
        if (existing is null) return false;
        existing.Name = dto.Name;
        existing.Phone = dto.Phone;
        existing.DeliveryAddress = dto.DeliveryAddress;
        await repository.UpdateAsync(existing);
        return true;
    }

    /// <summary>
    /// Удаляет клиента по идентификатору
    /// </summary>
    /// <param name="id">Идентификатор клиента</param>
    /// <returns>Статус удаления клиента</returns>
    public async Task<bool> DeleteAsync(int id)
    {
        var existing = await repository.GetByIdAsync(id);
        if (existing is null) return false;
        await repository.DeleteAsync(id);
        return true;
    }

    /// <summary>
    /// Собирает объект клиента для ответа
    /// </summary>
    private static CustomerDto Map(Customer x) => new(x.Id, x.Name, x.Phone, x.DeliveryAddress);
}