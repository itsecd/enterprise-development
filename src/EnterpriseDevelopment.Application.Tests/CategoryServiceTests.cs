using EnterpriseDevelopment.Contracts.DTOs.Categories;
using EnterpriseDevelopment.Application.Services;
using Xunit;

namespace EnterpriseDevelopment.Application.Tests;

/// <summary>
/// Тесты сервиса управления категориями блюд
/// </summary>
public class CategoryServiceTests : IClassFixture<TestRepositoriesFixture>
{
    private readonly CategoryService _service;

    /// <summary>
    /// Создаёт сервис категорий с тестовыми данными
    /// </summary>
    /// <param name="fixture">Фикстура тестовых репозиториев</param>
    public CategoryServiceTests(TestRepositoriesFixture fixture)
    {
        var repositories = fixture.CreateRepositories();

        _service = new CategoryService(
            repositories.Categories,
            repositories.Dishes);
    }

    /// <summary>
    /// Проверяет получение списка категорий
    /// </summary>
    [Fact]
    public async Task GetAll_ReturnsCategories()
    {
        Assert.NotEmpty(await _service.GetAllAsync(cancellationToken: TestContext.Current.CancellationToken));
    }

    /// <summary>
    /// Проверяет получение существующей категории по идентификатору
    /// </summary>
    [Fact]
    public async Task GetById_ExistingCategory_ReturnsCategory()
    {
        Assert.NotNull(await _service.GetByIdAsync(1, cancellationToken: TestContext.Current.CancellationToken));
    }

    /// <summary>
    /// Проверяет получение null для несуществующей категории
    /// </summary>
    [Fact]
    public async Task GetById_UnknownCategory_ReturnsNull()
    {
        Assert.Null(await _service.GetByIdAsync(999, cancellationToken: TestContext.Current.CancellationToken));
    }

    /// <summary>
    /// Проверяет создание новой категории
    /// </summary>
    [Fact]
    public async Task Create_ValidCategory_AddsCategory()
    {
        var created = await _service.CreateAsync(
            new CreateCategoryDto("Тестовая категория"),
            cancellationToken: TestContext.Current.CancellationToken);

        Assert.True(created.Id > 0);
        Assert.NotNull(await _service.GetByIdAsync(created.Id, cancellationToken: TestContext.Current.CancellationToken));
    }

    /// <summary>
    /// Проверяет изменение названия существующей категории
    /// </summary>
    [Fact]
    public async Task Update_ExistingCategory_ChangesName()
    {
        Assert.True(
            await _service.UpdateAsync(
                1,
                new UpdateCategoryDto("Обновлённая категория"),
                cancellationToken: TestContext.Current.CancellationToken));

        Assert.Equal(
            "Обновлённая категория",
            (await _service.GetByIdAsync(1, cancellationToken: TestContext.Current.CancellationToken))?.Name);
    }

    /// <summary>
    /// Проверяет запрет удаления категории с блюдами
    /// </summary>
    [Fact]
    public async Task Delete_CategoryWithDishes_ThrowsInvalidOperationException()
    {
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.DeleteAsync(1, cancellationToken: TestContext.Current.CancellationToken));
    }

    /// <summary>
    /// Проверяет успешное удаление новой категории без блюд
    /// </summary>
    [Fact]
    public async Task Delete_NewCategory_RemovesCategory()
    {
        var created = await _service.CreateAsync(
            new CreateCategoryDto("Категория для удаления"),
            cancellationToken: TestContext.Current.CancellationToken);

        Assert.True(await _service.DeleteAsync(created.Id, cancellationToken: TestContext.Current.CancellationToken));
        Assert.Null(await _service.GetByIdAsync(created.Id, cancellationToken: TestContext.Current.CancellationToken));
    }
}
