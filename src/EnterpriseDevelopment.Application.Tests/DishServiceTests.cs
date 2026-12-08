using EnterpriseDevelopment.Contracts.DTOs.Dishes;
using EnterpriseDevelopment.Application.Services;
using Xunit;

namespace EnterpriseDevelopment.Application.Tests;

/// <summary>
/// Тесты сервиса управления блюдами ресторанов
/// </summary>
public class DishServiceTests : IClassFixture<TestRepositoriesFixture>
{
    private readonly DishService _service;
    private readonly TestRepositoriesFixture _fixture;

    /// <summary>
    /// Создаёт сервис блюд с тестовыми данными
    /// </summary>
    /// <param name="fixture">Фикстура тестовых репозиториев</param>
    public DishServiceTests(TestRepositoriesFixture fixture)
    {
        _fixture = fixture;

        var repositories = fixture.CreateRepositories();

        _service = new DishService(
            repositories.Dishes,
            repositories.Categories,
            repositories.Restaurants,
            repositories.Orders);
    }

    /// <summary>
    /// Проверяет получение списка блюд
    /// </summary>
    [Fact]
    public async Task GetAll_ReturnsDishes()
    {
        Assert.NotEmpty(await _service.GetAllAsync(cancellationToken: TestContext.Current.CancellationToken));
    }

    /// <summary>
    /// Проверяет получение существующего блюда по идентификатору
    /// </summary>
    [Fact]
    public async Task GetById_ExistingDish_ReturnsDish()
    {
        Assert.NotNull(await _service.GetByIdAsync(1, cancellationToken: TestContext.Current.CancellationToken));
    }

    /// <summary>
    /// Проверяет получение null для несуществующего блюда
    /// </summary>
    [Fact]
    public async Task GetById_UnknownDish_ReturnsNull()
    {
        Assert.Null(await _service.GetByIdAsync(999, cancellationToken: TestContext.Current.CancellationToken));
    }

    /// <summary>
    /// Проверяет создание блюда и установку связей с рестораном и категорией
    /// </summary>
    [Fact]
    public async Task Create_ValidDish_AddsDish()
    {
        var created = await _service.CreateAsync(
            new CreateDishDto("Тестовая пицца", 400, 500m, 1, 1),
            cancellationToken: TestContext.Current.CancellationToken);

        Assert.True(created.Id > 0);
        Assert.NotNull(await _service.GetByIdAsync(created.Id, cancellationToken: TestContext.Current.CancellationToken));
        Assert.Equal(1, created.CategoryId);
        Assert.Equal(1, created.RestaurantId);
    }

    /// <summary>
    /// Проверяет изменение названия существующего блюда
    /// </summary>
    [Fact]
    public async Task Update_ExistingDish_ChangesName()
    {
        var updated = new UpdateDishDto(
            "Обновлённое блюдо", 350, 450m, 1, 1);

        Assert.True(await _service.UpdateAsync(1, updated, cancellationToken: TestContext.Current.CancellationToken));
        Assert.Equal("Обновлённое блюдо", (await _service.GetByIdAsync(1, cancellationToken: TestContext.Current.CancellationToken))?.Name);
    }

    /// <summary>
    /// Проверяет запрет удаления блюда, входящего в заказ
    /// </summary>
    [Fact]
    public async Task Delete_DishUsedInOrder_ThrowsInvalidOperationException()
    {
        var repositories = _fixture.CreateRepositories();

        var service = new DishService(
            repositories.Dishes,
            repositories.Categories,
            repositories.Restaurants,
            repositories.Orders);

        var dishId = repositories.Store.Orders
            .SelectMany(o => o.Dishes)
            .First().Id;

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.DeleteAsync(dishId, cancellationToken: TestContext.Current.CancellationToken));
    }

    /// <summary>
    /// Проверяет удаление блюда, не используемого в заказах
    /// </summary>
    [Fact]
    public async Task Delete_NewDish_RemovesDish()
    {
        var created = await _service.CreateAsync(
            new CreateDishDto("Блюдо для удаления", 200, 250m, 1, 1),
            cancellationToken: TestContext.Current.CancellationToken);

        Assert.True(await _service.DeleteAsync(created.Id, cancellationToken: TestContext.Current.CancellationToken));
        Assert.Null(await _service.GetByIdAsync(created.Id, cancellationToken: TestContext.Current.CancellationToken));
    }
}
