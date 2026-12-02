using FoodDelivery.Domain.Entities;

namespace FoodDelivery.Application;

/// <summary>Операции с коллекцией сущностей.</summary>
public interface IRepository<T> where T : class
{
    /// <summary>Получает все сущности.</summary>
    IReadOnlyList<T> GetAll();
    /// <summary>Находит сущность по идентификатору.</summary>
    T? GetById(int id);
    /// <summary>Добавляет сущность.</summary>
    T Add(T entity);
    /// <summary>Заменяет сущность.</summary>
    bool Update(int id, T entity);
    /// <summary>Удаляет сущность.</summary>
    bool Delete(int id);
}

/// <summary>Репозитории предметной области.</summary>
public interface IFoodDeliveryRepository
{
    /// <summary>Объект для согласованного доступа к данным.</summary>
    object SyncRoot { get; }
    /// <summary>Клиенты.</summary>
    IRepository<Client> Clients { get; }
    /// <summary>Рестораны.</summary>
    IRepository<Restaurant> Restaurants { get; }
    /// <summary>Категории.</summary>
    IRepository<DishCategory> Categories { get; }
    /// <summary>Блюда.</summary>
    IRepository<Dish> Dishes { get; }
    /// <summary>Заказы.</summary>
    IRepository<Order> Orders { get; }
    /// <summary>Позиции заказов.</summary>
    IRepository<OrderItem> OrderItems { get; }
}

/// <summary>Сущность не найдена.</summary>
public class EntityNotFoundException(string message) : Exception(message);
/// <summary>Удаление невозможно из-за связанных данных.</summary>
public class EntityConflictException(string message) : Exception(message);
