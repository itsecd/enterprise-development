using FoodDelivery.Application.Contracts.Analytics;
using FoodDelivery.Application.Contracts.Categories;
using FoodDelivery.Application.Contracts.Clients;
using FoodDelivery.Application.Contracts.Dishes;
using FoodDelivery.Application.Contracts.Orders;
using FoodDelivery.Application.Contracts.Restaurants;
using FoodDelivery.Domain;
using Mapster;

namespace FoodDelivery.Application.Mapping;

/// <summary>
/// Конфигурация маппинга Mapster между доменными сущностями и DTO.
/// </summary>
public class MappingRegister : IRegister
{
    /// <inheritdoc />
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Category, CategoryDto>();
        config.NewConfig<Client, ClientDto>();
        config.NewConfig<Restaurant, RestaurantDto>();
        config.NewConfig<Dish, DishDto>();
        config.NewConfig<OrderItem, OrderItemDto>();
        config.NewConfig<Order, OrderDto>();

        config.NewConfig<CategoryCreateUpdateDto, Category>()
            .Ignore(dest => dest.Id);

        config.NewConfig<ClientCreateUpdateDto, Client>()
            .Ignore(dest => dest.Id);

        config.NewConfig<RestaurantCreateUpdateDto, Restaurant>()
            .Ignore(dest => dest.Id);

        config.NewConfig<DishCreateUpdateDto, Dish>()
            .Ignore(dest => dest.Id)
            .Ignore(dest => dest.Category);

        config.NewConfig<OrderItemCreateUpdateDto, OrderItem>()
            .Ignore(dest => dest.Id)
            .Ignore(dest => dest.OrderId)
            .Ignore(dest => dest.Order!)
            .Ignore(dest => dest.Dish);

        config.NewConfig<OrderCreateUpdateDto, Order>()
            .Ignore(dest => dest.Id)
            .Ignore(dest => dest.Client)
            .Ignore(dest => dest.Restaurant)
            .Ignore(dest => dest.Items)
            .Ignore(dest => dest.TotalAmount);

        config.NewConfig<(Restaurant Restaurant, int OrderCount), TopRestaurantDto>()
            .MapWith(src => new TopRestaurantDto
            {
                Restaurant = src.Restaurant.Adapt<RestaurantDto>(config),
                OrderCount = src.OrderCount
            });

        config.NewConfig<(Client Client, decimal TotalSpent), TopSpendingClientDto>()
            .MapWith(src => new TopSpendingClientDto
            {
                Client = src.Client.Adapt<ClientDto>(config),
                TotalSpent = src.TotalSpent
            });

        config.NewConfig<(int CategoryId, string CategoryName, int OrderCount, decimal TotalCategorySum, decimal AverageCategoryAmount), CategorySummaryDto>()
            .MapWith(src => new CategorySummaryDto
            {
                CategoryId = src.CategoryId,
                CategoryName = src.CategoryName,
                OrderCount = src.OrderCount,
                TotalCategorySum = src.TotalCategorySum,
                AverageCategoryAmount = src.AverageCategoryAmount
            });
    }
}
