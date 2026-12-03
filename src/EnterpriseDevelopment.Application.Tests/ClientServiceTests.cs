using EnterpriseDevelopment.Contracts.DTOs.Clients;
using EnterpriseDevelopment.Application.Services;
using Xunit;

namespace EnterpriseDevelopment.Application.Tests;

/// <summary>
/// Тесты сервиса управления клиентами
/// </summary>
public class ClientServiceTests : IClassFixture<TestRepositoriesFixture>
{
    private readonly ClientService _service;

    /// <summary>
    /// Создаёт сервис клиентов с тестовыми данными
    /// </summary>
    /// <param name="fixture">Фикстура тестовых репозиториев</param>
    public ClientServiceTests(TestRepositoriesFixture fixture)
    {
        var repositories = fixture.CreateRepositories();

        _service = new ClientService(
            repositories.Clients,
            repositories.Orders);
    }

    /// <summary>
    /// Проверяет получение списка клиентов
    /// </summary>
    [Fact]
    public async Task GetAll_ReturnsClients()
    {
        Assert.NotEmpty(await _service.GetAllAsync());
    }

    /// <summary>
    /// Проверяет получение существующего клиента
    /// </summary>
    [Fact]
    public async Task GetById_ExistingClient_ReturnsClient()
    {
        Assert.NotNull(await _service.GetByIdAsync(1));
    }

    /// <summary>
    /// Проверяет получение null для несуществующего клиента
    /// </summary>
    [Fact]
    public async Task GetById_UnknownClient_ReturnsNull()
    {
        Assert.Null(await _service.GetByIdAsync(999));
    }

    /// <summary>
    /// Проверяет создание нового клиента
    /// </summary>
    [Fact]
    public async Task Create_ValidClient_AddsClient()
    {
        var client = new CreateClientDto(
            "Тестовый Клиент",
            "+79990000000",
            "Самара, ул. Тестовая, 1");

        var created = await _service.CreateAsync(client);

        Assert.True(created.Id > 0);
        Assert.NotNull(await _service.GetByIdAsync(created.Id));
    }

    /// <summary>
    /// Проверяет изменение имени существующего клиента
    /// </summary>
    [Fact]
    public async Task Update_ExistingClient_ChangesName()
    {
        var updated = new UpdateClientDto(
            "Новое имя",
            "+79990000001",
            "Самара, ул. Тестовая, 2");

        Assert.True(await _service.UpdateAsync(1, updated));
        Assert.Equal("Новое имя", (await _service.GetByIdAsync(1))?.FullName);
    }

    /// <summary>
    /// Проверяет запрет удаления клиента с заказами
    /// </summary>
    [Fact]
    public async Task Delete_ClientWithOrders_ReturnsFalse()
    {
        Assert.False(await _service.DeleteAsync(1));
    }

    /// <summary>
    /// Проверяет удаление клиента без заказов
    /// </summary>
    [Fact]
    public async Task Delete_NewClient_RemovesClient()
    {
        var created = await _service.CreateAsync(
            new CreateClientDto(
                "Для удаления",
                "+79990000002",
                "Самара"));

        Assert.True(await _service.DeleteAsync(created.Id));
        Assert.Null(await _service.GetByIdAsync(created.Id));
    }
}
