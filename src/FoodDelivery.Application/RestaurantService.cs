using FoodDelivery.Contracts;
using FoodDelivery.Domain.Entities;

namespace FoodDelivery.Application;

/// <summary>Работа с ресторанами.</summary>
public class RestaurantService(IFoodDeliveryRepository repository)
{
    /// <summary>Получает список.</summary>
    public IReadOnlyList<RestaurantDto> GetAll()
    {
        lock (repository.SyncRoot)
        {
            return repository.Restaurants.GetAll().Select(ToDto).ToArray();
        }
    }

    /// <summary>Находит запись по идентификатору.</summary>
    public RestaurantDto GetById(int id)
    {
        lock (repository.SyncRoot)
        {
            var entity = repository.Restaurants.GetById(id);
            if (entity is null) throw new EntityNotFoundException("Сущность не найдена.");
            return ToDto(entity);
        }
    }

    /// <summary>Добавляет запись.</summary>
    public RestaurantDto Create(RestaurantDto dto)
    {
        lock (repository.SyncRoot)
        {
            Validate(dto);
            var entity = ToEntity(dto);
            repository.Restaurants.Add(entity);
            return ToDto(entity);
        }
    }

    /// <summary>Изменяет запись.</summary>
    public void Update(int id, RestaurantDto dto)
    {
        lock (repository.SyncRoot)
        {
            if (repository.Restaurants.GetById(id) is null)
                throw new EntityNotFoundException("Сущность не найдена.");
            Validate(dto);
            repository.Restaurants.Update(id, ToEntity(dto));
        }
    }

    /// <summary>Удаляет запись.</summary>
    public void Delete(int id)
    {
        lock (repository.SyncRoot)
        {
            if (repository.Restaurants.GetById(id) is null)
                throw new EntityNotFoundException("Сущность не найдена.");

            if (repository.Orders.GetAll().Any(order => order.RestaurantId == id) || repository.Dishes.GetAll().Any(dish => dish.RestaurantId == id))
                throw new EntityConflictException("На сущность есть ссылки.");

            repository.Restaurants.Delete(id);
        }
    }

    private void Validate(RestaurantDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name) || string.IsNullOrWhiteSpace(dto.Address))
            throw new ArgumentException("Обязательные текстовые поля должны быть заполнены.");

    }

    private static RestaurantDto ToDto(Restaurant entity) => new(entity.Id, entity.Name, entity.Address, entity.Rating, entity.OpeningTime, entity.ClosingTime);

    private static Restaurant ToEntity(RestaurantDto dto) => new() { Name = dto.Name, Address = dto.Address, Rating = dto.Rating, OpeningTime = dto.OpeningTime, ClosingTime = dto.ClosingTime };
}
