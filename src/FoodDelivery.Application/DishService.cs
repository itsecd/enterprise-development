using FoodDelivery.Contracts;
using FoodDelivery.Domain.Entities;

namespace FoodDelivery.Application;

/// <summary>Работа с блюдами.</summary>
public class DishService(IFoodDeliveryRepository repository)
{
    /// <summary>Получает список.</summary>
    public IReadOnlyList<DishDto> GetAll()
    {
        lock (repository.SyncRoot)
        {
            return repository.Dishes.GetAll().Select(ToDto).ToArray();
        }
    }

    /// <summary>Находит запись по идентификатору.</summary>
    public DishDto GetById(int id)
    {
        lock (repository.SyncRoot)
        {
            var entity = repository.Dishes.GetById(id);
            if (entity is null) throw new EntityNotFoundException("Сущность не найдена.");
            return ToDto(entity);
        }
    }

    /// <summary>Добавляет запись.</summary>
    public DishDto Create(DishDto dto)
    {
        lock (repository.SyncRoot)
        {
            Validate(dto);
            var entity = ToEntity(dto);
            repository.Dishes.Add(entity);
            return ToDto(entity);
        }
    }

    /// <summary>Изменяет запись.</summary>
    public void Update(int id, DishDto dto)
    {
        lock (repository.SyncRoot)
        {
            if (repository.Dishes.GetById(id) is null)
                throw new EntityNotFoundException("Сущность не найдена.");
            Validate(dto);
            repository.Dishes.Update(id, ToEntity(dto));
        }
    }

    /// <summary>Удаляет запись.</summary>
    public void Delete(int id)
    {
        lock (repository.SyncRoot)
        {
            if (repository.Dishes.GetById(id) is null)
                throw new EntityNotFoundException("Сущность не найдена.");

            if (repository.OrderItems.GetAll().Any(item => item.DishId == id))
                throw new EntityConflictException("На сущность есть ссылки.");

            repository.Dishes.Delete(id);
        }
    }

    private void Validate(DishDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            throw new ArgumentException("Обязательные текстовые поля должны быть заполнены.");

        if (!(repository.Categories.GetById(dto.CategoryId) != null && repository.Restaurants.GetById(dto.RestaurantId) != null))
            throw new ArgumentException("Связанная сущность не найдена.");

    }

    private static DishDto ToDto(Dish entity) => new(entity.Id, entity.Name, entity.Weight, entity.Price, entity.CategoryId, entity.RestaurantId);

    private static Dish ToEntity(DishDto dto) => new() { Name = dto.Name, Weight = dto.Weight, Price = dto.Price, CategoryId = dto.CategoryId, RestaurantId = dto.RestaurantId };
}
