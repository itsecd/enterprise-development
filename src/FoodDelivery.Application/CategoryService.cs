using FoodDelivery.Contracts;
using FoodDelivery.Domain.Entities;

namespace FoodDelivery.Application;

/// <summary>Работа с категориями.</summary>
public class CategoryService(IFoodDeliveryRepository repository)
{
    /// <summary>Получает список.</summary>
    public IReadOnlyList<CategoryDto> GetAll()
    {
        lock (repository.SyncRoot)
        {
            return repository.Categories.GetAll().Select(ToDto).ToArray();
        }
    }

    /// <summary>Находит запись по идентификатору.</summary>
    public CategoryDto GetById(int id)
    {
        lock (repository.SyncRoot)
        {
            var entity = repository.Categories.GetById(id);
            if (entity is null) throw new EntityNotFoundException("Сущность не найдена.");
            return ToDto(entity);
        }
    }

    /// <summary>Добавляет запись.</summary>
    public CategoryDto Create(CategoryDto dto)
    {
        lock (repository.SyncRoot)
        {
            Validate(dto);
            var entity = ToEntity(dto);
            repository.Categories.Add(entity);
            return ToDto(entity);
        }
    }

    /// <summary>Изменяет запись.</summary>
    public void Update(int id, CategoryDto dto)
    {
        lock (repository.SyncRoot)
        {
            if (repository.Categories.GetById(id) is null)
                throw new EntityNotFoundException("Сущность не найдена.");
            Validate(dto);
            repository.Categories.Update(id, ToEntity(dto));
        }
    }

    /// <summary>Удаляет запись.</summary>
    public void Delete(int id)
    {
        lock (repository.SyncRoot)
        {
            if (repository.Categories.GetById(id) is null)
                throw new EntityNotFoundException("Сущность не найдена.");

            if (repository.Dishes.GetAll().Any(dish => dish.CategoryId == id))
                throw new EntityConflictException("На сущность есть ссылки.");

            repository.Categories.Delete(id);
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
