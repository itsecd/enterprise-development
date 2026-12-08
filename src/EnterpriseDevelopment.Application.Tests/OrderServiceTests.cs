using EnterpriseDevelopment.Contracts.DTOs.Orders;
using EnterpriseDevelopment.Application.Services;
using EnterpriseDevelopment.Domain;
using Xunit;

namespace EnterpriseDevelopment.Application.Tests;

/// <summary>
/// Тесты сервиса управления заказами
/// </summary>
public class OrderServiceTests : IClassFixture<TestRepositoriesFixture>
{
    private readonly DataSeeder _data;
    private readonly OrderService _service;

    /// <summary>
    /// Создаёт тестовое хранилище данных и сервис заказов
    /// </summary>
    /// <param name="fixture">Фикстура тестовых репозиториев</param>
    public OrderServiceTests(TestRepositoriesFixture fixture)
    {
        _data = new DataSeeder();

        var repositories = fixture.CreateRepositories(_data);

        _service = new OrderService(
            repositories.Orders,
            repositories.Clients,
            repositories.Restaurants,
            repositories.Dishes);
    }

    /// <summary>
    /// Проверяет получение списка заказов
    /// </summary>
    [Fact]
    public async Task GetAll_ReturnsOrders()
    {
        Assert.NotEmpty(await _service.GetAllAsync(cancellationToken: TestContext.Current.CancellationToken));
    }

    /// <summary>
    /// Проверяет получение существующего заказа
    /// </summary>
    [Fact]
    public async Task GetById_ExistingOrder_ReturnsOrder()
    {
        Assert.NotNull(await _service.GetByIdAsync(1, cancellationToken: TestContext.Current.CancellationToken));
    }

    /// <summary>
    /// Проверяет получение null для несуществующего заказа
    /// </summary>
    [Fact]
    public async Task GetById_UnknownOrder_ReturnsNull()
    {
        Assert.Null(await _service.GetByIdAsync(999, cancellationToken: TestContext.Current.CancellationToken));
    }

    /// <summary>
    /// Проверяет создание заказа с корректными данными
    /// </summary>
    [Fact]
    public async Task Create_ValidOrder_AddsOrder()
    {
        var createdAt = new DateTimeOffset(
            2026, 10, 20, 12, 0, 0, TimeSpan.Zero);

        var deliveredAt = createdAt.AddMinutes(35);

        var dishId = _data.Dishes
            .First(d => d.RestaurantId == 1).Id;

        var created = await _service.CreateAsync(new CreateOrderDto(
            1, 1, new List<int> { dishId }, createdAt, deliveredAt),
            cancellationToken: TestContext.Current.CancellationToken);

        Assert.True(created.Id > 0);
        Assert.NotNull(await _service.GetByIdAsync(created.Id, cancellationToken: TestContext.Current.CancellationToken));
        Assert.Single(created.DishIds);
        Assert.Equal(TimeSpan.FromMinutes(35), created.DeliveryTime);
    }

    /// <summary>
    /// Проверяет изменение времени доставки существующего заказа
    /// </summary>
    [Fact]
    public async Task Update_ExistingOrder_ChangesDeliveryTime()
    {
        var createdAt = new DateTimeOffset(
            2026, 10, 20, 12, 0, 0, TimeSpan.Zero);

        var deliveredAt = createdAt.AddMinutes(45);

        var dishId = _data.Dishes
            .First(d => d.RestaurantId == 1).Id;

        var result = await _service.UpdateAsync(1, new UpdateOrderDto(
            1, 1, new List<int> { dishId }, createdAt, deliveredAt),
            cancellationToken: TestContext.Current.CancellationToken);

        Assert.True(result);
        Assert.Equal(
            TimeSpan.FromMinutes(45),
            (await _service.GetByIdAsync(1, cancellationToken: TestContext.Current.CancellationToken))?.DeliveryTime);
    }

    /// <summary>
    /// Проверяет удаление существующего заказа
    /// </summary>
    [Fact]
    public async Task Delete_ExistingOrder_RemovesOrder()
    {
        Assert.True(await _service.DeleteAsync(1, cancellationToken: TestContext.Current.CancellationToken));
        Assert.Null(await _service.GetByIdAsync(1, cancellationToken: TestContext.Current.CancellationToken));
    }

    /// <summary>
    /// Проверяет результат удаления несуществующего заказа
    /// </summary>
    [Fact]
    public async Task Delete_UnknownOrder_ReturnsFalse()
    {
        Assert.False(await _service.DeleteAsync(999, cancellationToken: TestContext.Current.CancellationToken));
    }

    /// <summary>
    /// Проверяет возникновение исключения при создании заказа
    /// с несуществующим клиентом
    /// </summary>
    [Fact]
    public async Task Create_UnknownClient_ThrowsKeyNotFoundException()
    {
        var createdAt = new DateTimeOffset(
            2026, 10, 20, 12, 0, 0, TimeSpan.Zero);

        var dishId = _data.Dishes
            .First(d => d.RestaurantId == 1).Id;

        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            _service.CreateAsync(new CreateOrderDto(
                999, 1, new List<int> { dishId },
                createdAt, createdAt.AddMinutes(30)),
                cancellationToken: TestContext.Current.CancellationToken));
    }
}
