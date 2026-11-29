using FoodDelivery.Domain.Entities;

namespace FoodDelivery.Application.Repositories;

/// <summary>
/// Репозиторий категорий блюд.
/// </summary>
public interface ICategoryRepository
{
    /// <summary>
    /// Возвращает все категории.
    /// </summary>
    public Task<IReadOnlyList<Category>> GetAllAsync(CancellationToken ct = default);

    /// <summary>
    /// Возвращает категорию по идентификатору.
    /// </summary>
    public Task<Category?> GetByIdAsync(int id, CancellationToken ct = default);

    /// <summary>
    /// Проверяет существование категории.
    /// </summary>
    public Task<bool> ExistsAsync(int id, CancellationToken ct = default);

    /// <summary>
    /// Проверяет, ссылаются ли блюда на указанную категорию.
    /// </summary>
    public Task<bool> HasDishesAsync(int id, CancellationToken ct = default);

    /// <summary>
    /// Добавляет новую категорию и сохраняет изменения.
    /// </summary>
    public Task AddAsync(Category category, CancellationToken ct = default);

    /// <summary>
    /// Сохраняет изменения отслеживаемой категории.
    /// </summary>
    public Task SaveChangesAsync(CancellationToken ct = default);

    /// <summary>
    /// Удаляет категорию и сохраняет изменения.
    /// </summary>
    public Task RemoveAsync(Category category, CancellationToken ct = default);
}
