using EnterpriseDevelopment.Contracts.DTOs.Restaurants;
using EnterpriseDevelopment.Application.Services;
using Xunit;

namespace EnterpriseDevelopment.Application.Tests;

/// <summary>
/// Тесты сервиса управления ресторанами
/// </summary>
public class RestaurantServiceTests : IClassFixture<TestRepositoriesFixture>
{
    private readonly RestaurantService _service;

    /// <summary>
    /// Создаёт сервис ресторанов с тестовыми данными
    /// </summary>
    /// <param name="fixture">Фикстура тестовых репозиториев</param>
    public RestaurantServiceTests(TestRepositoriesFixture fixture)
    {
        var repositories = fixture.CreateRepositories();

        _service = new RestaurantService(
            repositories.Restaurants,
            repositories.Dishes,
            repositories.Orders);
    }

    /// <summary>
    /// Проверяет получение списка ресторанов
    /// </summary>
    [Fact]
    public async Task GetAll_ReturnsRestaurants()
    {
        var result = await _service.GetAllAsync();

        Assert.NotEmpty(result);
    }

    /// <summary>
    /// Проверяет получение существующего ресторана
    /// </summary>
    [Fact]
    public async Task GetById_ExistingRestaurant_ReturnsRestaurant()
    {
        var restaurant = await _service.GetByIdAsync(1);

        Assert.NotNull(restaurant);
        Assert.Equal(1, restaurant.Id);
    }

    /// <summary>
    /// Проверяет получение null для несуществующего ресторана
    /// </summary>
    [Fact]
    public async Task GetById_UnknownRestaurant_ReturnsNull()
    {
        var restaurant = await _service.GetByIdAsync(999);

        Assert.Null(restaurant);
    }

    /// <summary>
    /// Проверяет результат удаления несуществующего ресторана
    /// </summary>
    [Fact]
    public async Task Delete_UnknownRestaurant_ReturnsFalse()
    {
        var result = await _service.DeleteAsync(999);

        Assert.False(result);
    }

    /// <summary>
    /// Проверяет запрет удаления ресторана с существующими заказами
    /// </summary>
    [Fact]
    public async Task Delete_RestaurantWithOrders_ReturnsFalse()
    {
        var result = await _service.DeleteAsync(1);

        Assert.False(result);
        Assert.NotNull(await _service.GetByIdAsync(1));
    }

    /// <summary>
    /// Проверяет создание нового ресторана
    /// </summary>
    [Fact]
    public async Task Create_ValidRestaurant_AddsRestaurant()
    {
        var restaurant = new CreateRestaurantDto(
            "Новый ресторан",
            "Самара, ул. Тестовая, 1",
            4.5,
            new TimeOnly(9, 0),
            new TimeOnly(22, 0));

        var created = await _service.CreateAsync(restaurant);

        Assert.True(created.Id > 0);
        Assert.NotNull(await _service.GetByIdAsync(created.Id));
        Assert.Equal("Новый ресторан", created.Name);
    }

    /// <summary>
    /// Проверяет изменение названия существующего ресторана
    /// </summary>
    [Fact]
    public async Task Update_ExistingRestaurant_ChangesName()
    {
        var restaurant = await _service.GetByIdAsync(1);

        Assert.NotNull(restaurant);

        var updated = new UpdateRestaurantDto(
            "Обновлённый ресторан",
            restaurant.Address,
            restaurant.Rating,
            restaurant.OpeningTime,
            restaurant.ClosingTime);

        var result = await _service.UpdateAsync(1, updated);

        Assert.True(result);
        Assert.Equal(
            "Обновлённый ресторан",
            (await _service.GetByIdAsync(1))?.Name);
    }

    /// <summary>
    /// Проверяет удаление ресторана без связанных заказов и блюд
    /// </summary>
    [Fact]
    public async Task Delete_NewRestaurant_RemovesRestaurant()
    {
        var restaurant = new CreateRestaurantDto(
            "Ресторан для удаления",
            "Самара, ул. Тестовая, 2",
            4.0,
            new TimeOnly(9, 0),
            new TimeOnly(22, 0));

        var created = await _service.CreateAsync(restaurant);

        var result = await _service.DeleteAsync(created.Id);

        Assert.True(result);
        Assert.Null(await _service.GetByIdAsync(created.Id));
    }
}
