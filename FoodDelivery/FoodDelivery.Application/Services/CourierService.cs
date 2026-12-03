using FoodDelivery.Contracts.Dtos;
using FoodDelivery.Contracts.Interfaces;
using FoodDelivery.Domain.Entities;
using FoodDelivery.Domain.Interfaces;

namespace FoodDelivery.Application.Services;

/// <summary>
/// Управляет курьерами для доставки заказов
/// </summary>
/// <param name="repository">Репозиторий курьеров</param>
public sealed class CourierService(ICourierRepository repository) : ICourierService
{
    /// <summary>
    /// Возвращает список всех курьеров
    /// </summary>
    /// <returns>Список курьеров</returns>
    public async Task<IReadOnlyList<CourierDto>> GetAllAsync() =>
        (await repository.GetAllAsync()).Select(Map).ToList();

    /// <summary>
    /// Находит курьера по идентификатору
    /// </summary>
    /// <param name="id">Идентификатор курьера</param>
    /// <returns>Данные курьера</returns>
    public async Task<CourierDto?> GetByIdAsync(int id) =>
        await repository.GetByIdAsync(id) is { } x ? Map(x) : null;

    /// <summary>
    /// Регистрирует нового курьера в системе
    /// </summary>
    /// <param name="dto">Данные нового курьера</param>
    /// <returns>Созданный курьер</returns>
    public async Task<CourierDto> CreateAsync(CreateCourierDto dto)
    {
        var entity = new Courier
        {
            FullName = dto.FullName,
            Phone = dto.Phone,
            Vehicle = dto.Vehicle,
            IsActive = dto.IsActive
        };
        await repository.AddAsync(entity);
        return Map(entity);
    }

    /// <summary>
    /// Обновляет информацию о курьере
    /// </summary>
    /// <param name="id">Идентификатор курьера</param>
    /// <param name="dto">Новые данные курьера</param>
    /// <returns>Статус обновления курьера</returns>
    public async Task<bool> UpdateAsync(int id, CreateCourierDto dto)
    {
        var existing = await repository.GetByIdAsync(id);
        if (existing is null) return false;
        existing.FullName = dto.FullName;
        existing.Phone = dto.Phone;
        existing.Vehicle = dto.Vehicle;
        existing.IsActive = dto.IsActive;
        await repository.UpdateAsync(existing);
        return true;
    }

    /// <summary>
    /// Удаляет курьера по идентификатору
    /// </summary>
    /// <param name="id">Идентификатор курьера</param>
    /// <returns>Статус удаления курьера</returns>
    public async Task<bool> DeleteAsync(int id)
    {
        var existing = await repository.GetByIdAsync(id);
        if (existing is null) return false;
        await repository.DeleteAsync(id);
        return true;
    }

    /// <summary>
    /// Преобразует сущность курьера в объект ответа
    /// </summary>
    private static CourierDto Map(Courier x) =>
        new(x.Id, x.FullName, x.Phone, x.Vehicle ?? string.Empty, x.IsActive);
}