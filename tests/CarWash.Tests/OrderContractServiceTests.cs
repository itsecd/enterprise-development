using System.ComponentModel.DataAnnotations;
using CarWash.Application.Services;
using CarWash.Contracts.Messaging;
using CarWash.Domain.Data;
using CarWash.Infrastructure.InMemory.Repositories;
using CarWash.Shared.Enums;

namespace CarWash.Tests;

/// <summary>
/// Юнит-тесты сервиса, который сохраняет заказы из контрактов генератора.
/// Для каждого теста создаются новые репозитории в памяти, поэтому тесты не влияют друг на друга
/// </summary>
public class OrderContractServiceTests
{
    private readonly ClientRepository _clients = new();
    private readonly CarRepository _cars = new();
    private readonly ServiceRepository _services = new();
    private readonly OrderRepository _orders = new();
    private readonly OrderContractService _service;

    /// <summary>
    /// Создаёт сервис поверх репозиториев в памяти
    /// </summary>
    public OrderContractServiceTests()
    {
        _service = new(_clients, _cars, _services, _orders);
    }

    /// <summary>
    /// Если клиента, автомобиля и услуги ещё нет, они создаются вместе с заказом
    /// </summary>
    [Fact]
    public async Task ImportAsync_NewClientCarAndService_CreatesThemAndOrder()
    {
        var contract = CreateNewContract();
        var clientsBefore = (await _clients.GetAllAsync()).Count();
        var carsBefore = (await _cars.GetAllAsync()).Count();
        var servicesBefore = (await _services.GetAllAsync()).Count();
        var ordersBefore = (await _orders.GetAllAsync()).Count();

        var orderId = await _service.ImportAsync(contract);

        var order = await _orders.GetByIdAsync(orderId);
        Assert.NotNull(order);
        Assert.Equal(contract.ClientFullName, order.Client.FullName);
        Assert.Equal(contract.LicensePlate, order.Car.LicensePlate);
        Assert.Equal(contract.ServiceName, order.Service.Name);
        Assert.Equal(contract.StartTime, order.StartTime);
        Assert.Equal(contract.BoxNumber, order.BoxNumber);
        Assert.Contains(order.Car, order.Client.Cars);
        Assert.Equal(clientsBefore + 1, (await _clients.GetAllAsync()).Count());
        Assert.Equal(carsBefore + 1, (await _cars.GetAllAsync()).Count());
        Assert.Equal(servicesBefore + 1, (await _services.GetAllAsync()).Count());
        Assert.Equal(ordersBefore + 1, (await _orders.GetAllAsync()).Count());
    }

    /// <summary>
    /// Если клиент, автомобиль и услуга уже есть, используются существующие записи, а создаётся только заказ
    /// </summary>
    [Fact]
    public async Task ImportAsync_ExistingClientCarAndService_ReusesThemAndCreatesOnlyOrder()
    {
        var client = DataSeed.Clients[0];
        var car = DataSeed.Cars[0];
        var service = DataSeed.Services[0];
        var contract = new OrderContract
        {
            ClientFullName = client.FullName,
            ClientPhone = client.Phone,
            LicensePlate = car.LicensePlate,
            CarBrand = car.Brand,
            ServiceName = service.Name,
            ServiceCategory = service.Category,
            ServicePrice = service.Price,
            ServiceDurationMinutes = service.DurationMinutes,
            StartTime = new DateTime(2026, 12, 1, 12, 0, 0),
            BoxNumber = 1
        };
        var clientsBefore = (await _clients.GetAllAsync()).Count();
        var carsBefore = (await _cars.GetAllAsync()).Count();
        var servicesBefore = (await _services.GetAllAsync()).Count();
        var ordersBefore = (await _orders.GetAllAsync()).Count();

        var orderId = await _service.ImportAsync(contract);

        var order = await _orders.GetByIdAsync(orderId);
        Assert.NotNull(order);
        Assert.Equal(client.Id, order.Client.Id);
        Assert.Equal(car.Id, order.Car.Id);
        Assert.Equal(service.Id, order.Service.Id);
        Assert.Equal(clientsBefore, (await _clients.GetAllAsync()).Count());
        Assert.Equal(carsBefore, (await _cars.GetAllAsync()).Count());
        Assert.Equal(servicesBefore, (await _services.GetAllAsync()).Count());
        Assert.Equal(ordersBefore + 1, (await _orders.GetAllAsync()).Count());
    }

    /// <summary>
    /// Повторный контракт с теми же данными не создаёт дубликатов клиента, автомобиля и услуги
    /// </summary>
    [Fact]
    public async Task ImportAsync_SameContractTwice_CreatesTwoOrdersButNoDuplicates()
    {
        var contract = CreateNewContract();
        var clientsBefore = (await _clients.GetAllAsync()).Count();
        var carsBefore = (await _cars.GetAllAsync()).Count();
        var servicesBefore = (await _services.GetAllAsync()).Count();
        var ordersBefore = (await _orders.GetAllAsync()).Count();

        await _service.ImportAsync(contract);
        await _service.ImportAsync(contract);

        Assert.Equal(clientsBefore + 1, (await _clients.GetAllAsync()).Count());
        Assert.Equal(carsBefore + 1, (await _cars.GetAllAsync()).Count());
        Assert.Equal(servicesBefore + 1, (await _services.GetAllAsync()).Count());
        Assert.Equal(ordersBefore + 2, (await _orders.GetAllAsync()).Count());
    }

    /// <summary>
    /// Некорректный контракт отклоняется, и ничего не сохраняется
    /// </summary>
    [Fact]
    public async Task ImportAsync_InvalidContract_ThrowsValidationExceptionAndSavesNothing()
    {
        var contract = CreateNewContract();
        contract.BoxNumber = 0;
        var ordersBefore = (await _orders.GetAllAsync()).Count();

        await Assert.ThrowsAsync<ValidationException>(() => _service.ImportAsync(contract));

        Assert.Equal(ordersBefore, (await _orders.GetAllAsync()).Count());
    }

    private static OrderContract CreateNewContract() => new()
    {
        ClientFullName = "Тестов Тест Тестович",
        ClientPhone = "+79990000000",
        LicensePlate = "Т123ТТ777",
        CarBrand = "Test Car",
        ServiceName = "Тестовая услуга",
        ServiceCategory = CarCategory.Passenger,
        ServicePrice = 999m,
        ServiceDurationMinutes = 30,
        StartTime = new DateTime(2026, 12, 1, 12, 0, 0),
        BoxNumber = 2
    };
}
