using FoodDelivery.Application.Contracts.Dto;
using FoodDelivery.Application.Contracts.Interfaces;
using FoodDelivery.Application.Services;
using FoodDelivery.Infrastructure.InMemory.Repositories;

namespace FoodDelivery.Tests;

/// <summary>
/// Фикстура для тестирования прикладных сервисов службы доставки еды на базе InMemory-репозиториев
/// </summary>
public class FoodDeliveryFixture
{
    /// <summary>
    /// Служба категорий блюд
    /// </summary>
    public IDishCategoryService CategoryService { get; }

    /// <summary>
    /// Служба ресторанов
    /// </summary>
    public IRestaurantService RestaurantService { get; }

    /// <summary>
    /// Служба блюд
    /// </summary>
    public IApplicationService<DishDto, DishCreateUpdateDto, int> DishService { get; }

    /// <summary>
    /// Служба клиентов
    /// </summary>
    public ICustomerService CustomerService { get; }

    /// <summary>
    /// Служба курьеров
    /// </summary>
    public ICourierService CourierService { get; }

    /// <summary>
    /// Служба заказов
    /// </summary>
    public IOrderService OrderService { get; }

    /// <summary>
    /// Служба позиций заказов
    /// </summary>
    public IApplicationService<OrderItemDto, OrderItemCreateUpdateDto, int> OrderItemService { get; }

    /// <summary>
    /// Служба аналитических запросов
    /// </summary>
    public IAnalyticsService AnalyticsService { get; }

    /// <summary>
    /// Инициализирует фикстуру с InMemory-репозиториями и прикладными сервисами
    /// </summary>
    public FoodDeliveryFixture()
    {
        var categoryRepo = new DishCategoryInMemoryRepository();
        var restaurantRepo = new RestaurantInMemoryRepository();
        var dishRepo = new DishInMemoryRepository();
        var customerRepo = new CustomerInMemoryRepository();
        var courierRepo = new CourierInMemoryRepository();
        var orderItemRepo = new OrderItemInMemoryRepository();
        var orderRepo = new OrderInMemoryRepository(orderItemRepo);

        CategoryService = new DishCategoryService(categoryRepo, dishRepo);
        RestaurantService = new RestaurantService(restaurantRepo, dishRepo, orderRepo);
        DishService = new DishService(dishRepo, categoryRepo, restaurantRepo);
        CustomerService = new CustomerService(customerRepo, orderRepo);
        CourierService = new CourierService(courierRepo, orderRepo);
        OrderService = new OrderService(orderRepo, orderItemRepo, customerRepo, restaurantRepo, courierRepo, dishRepo);
        OrderItemService = new OrderItemService(orderItemRepo, orderRepo, dishRepo);
        AnalyticsService = new AnalyticsService(categoryRepo, restaurantRepo, orderRepo, orderItemRepo);
    }
}
