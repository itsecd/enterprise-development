using FoodDelivery.Contracts;
using FoodDelivery.Domain.Entities;

namespace FoodDelivery.Application;

/// <summary>
/// Работа с категориями.
/// </summary>
/// <param name="categories">Репозиторий категорий блюд.</param>
/// <param name="dishes">Репозиторий блюд.</param>
/// <param name="dataLock">Общая блокировка для операций с данными.</param>
public class CategoryService(
    IRepository<DishCategory> categories,
    IRepository<Dish> dishes,
    Lock dataLock)
{
    /// <summary>
    /// Возвращает список категорий блюд.
    /// </summary>
    public IReadOnlyList<CategoryDto> GetAll()
    {
        lock (dataLock)
        {
            return categories.GetAll().Select(ToDto).ToArray();
        }
    }

    /// <summary>
    /// Возвращает категорию блюд по идентификатору <paramref name="id"/>.
    /// </summary>
    /// <param name="id">Идентификатор категории блюд.</param>
    public CategoryDto GetById(int id)
    {
        lock (dataLock)
        {
            var entity = categories.GetById(id);
            if (entity is null) throw new EntityNotFoundException("Сущность не найдена.");
            return ToDto(entity);
        }
    }

    /// <summary>
    /// Создаёт категорию блюд по данным <paramref name="dto"/>.
    /// </summary>
    /// <param name="dto">Данные для создания категории блюд.</param>
    public CategoryDto Create(CategoryDto dto)
    {
        lock (dataLock)
        {
            Validate(dto);
            var entity = ToEntity(dto);
            categories.Add(entity);
            return ToDto(entity);
        }
    }

    /// <summary>
    /// Изменяет категорию блюд с идентификатором <paramref name="id"/> по данным <paramref name="dto"/>.
    /// </summary>
    /// <param name="id">Идентификатор категории блюд.</param>
    /// <param name="dto">Новые данные категории блюд.</param>
    public void Update(int id, CategoryDto dto)
    {
        lock (dataLock)
        {
            if (categories.GetById(id) is null)
                throw new EntityNotFoundException("Сущность не найдена.");
            Validate(dto);
            categories.Update(id, ToEntity(dto));
        }
    }

    /// <summary>
    /// Удаляет категорию блюд с идентификатором <paramref name="id"/>.
    /// </summary>
    /// <param name="id">Идентификатор категории блюд.</param>
    public void Delete(int id)
    {
        lock (dataLock)
        {
            if (categories.GetById(id) is null)
                throw new EntityNotFoundException("Сущность не найдена.");

            if (dishes.GetAll().Any(dish => dish.CategoryId == id))
                throw new EntityConflictException("На сущность есть ссылки.");

            categories.Delete(id);
        }
    }

    private void Validate(CategoryDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            throw new ArgumentException("Обязательные текстовые поля должны быть заполнены.");

    }

    private static CategoryDto ToDto(DishCategory entity) => new(entity.Id, entity.Name);

    private static DishCategory ToEntity(CategoryDto dto) => new() { Name = dto.Name };
}
