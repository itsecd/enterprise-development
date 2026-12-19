using FoodDelivery.Contracts;
using FoodDelivery.Domain.Entities;

namespace FoodDelivery.Application;

/// <summary>
/// Работа с категориями.
/// </summary>
/// <param name="categories">Репозиторий категорий блюд.</param>
/// <param name="dishes">Репозиторий блюд.</param>
public class CategoryService(
    IRepository<DishCategory> categories,
    IRepository<Dish> dishes) : ICategoryService
{
    /// <summary>
    /// Возвращает список категорий блюд.
    /// </summary>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    public async Task<IReadOnlyList<CategoryDto>> GetAllAsync(CancellationToken cancellationToken)
    {
        return (await categories.GetAllAsync(cancellationToken)).Select(ToDto).ToArray();
    }

    /// <summary>
    /// Возвращает категорию блюд по идентификатору <paramref name="id"/>.
    /// </summary>
    /// <param name="id">Идентификатор категории блюд.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    public async Task<CategoryDto> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        var entity = await categories.GetByIdAsync(id, cancellationToken);
        if (entity is null) throw new EntityNotFoundException("Сущность не найдена.");
        return ToDto(entity);
    }

    /// <summary>
    /// Создаёт категорию блюд по данным <paramref name="dto"/>.
    /// </summary>
    /// <param name="dto">Данные для создания категории блюд.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    public async Task<CategoryDto> CreateAsync(CategoryCreateUpdateDto dto, CancellationToken cancellationToken)
    {
        Validate(dto);
        var entity = ToEntity(dto);
        var created = await categories.AddAsync(entity, cancellationToken);
        return ToDto(created);
    }

    /// <summary>
    /// Изменяет категорию блюд с идентификатором <paramref name="id"/> по данным <paramref name="dto"/>.
    /// </summary>
    /// <param name="id">Идентификатор категории блюд.</param>
    /// <param name="dto">Новые данные категории блюд.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    public async Task UpdateAsync(int id, CategoryCreateUpdateDto dto, CancellationToken cancellationToken)
    {
        if (!await categories.AnyAsync(entity => entity.Id == id, cancellationToken))
            throw new EntityNotFoundException("Сущность не найдена.");
        Validate(dto);
        if (!await categories.UpdateAsync(id, ToEntity(dto), cancellationToken))
            throw new EntityNotFoundException("Сущность не найдена.");
    }

    /// <summary>
    /// Удаляет категорию блюд с идентификатором <paramref name="id"/>.
    /// </summary>
    /// <param name="id">Идентификатор категории блюд.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        if (!await categories.AnyAsync(entity => entity.Id == id, cancellationToken))
            throw new EntityNotFoundException("Сущность не найдена.");

        if (await dishes.AnyAsync(dish => dish.CategoryId == id, cancellationToken))
            throw new EntityConflictException("На сущность есть ссылки.");

        if (!await categories.DeleteAsync(id, cancellationToken))
            throw new EntityNotFoundException("Сущность не найдена.");
    }

    private static void Validate(CategoryCreateUpdateDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            throw new ArgumentException("Обязательные текстовые поля должны быть заполнены.");
    }

    private static CategoryDto ToDto(DishCategory entity) => new(entity.Id, entity.Name);

    private static DishCategory ToEntity(CategoryCreateUpdateDto dto) => new() { Name = dto.Name };
}
