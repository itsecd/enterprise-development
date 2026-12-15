using AutoService.Application;
using AutoService.Contracts;
using AutoService.Domain;
using NSubstitute;

namespace AutoService.Tests;

/// <summary>Проверяет бизнес-правила заказа без HTTP и базы данных.</summary>
public class OrderServiceTests
{
    private readonly IOrderRepository _orders = Substitute.For<IOrderRepository>();
    private readonly IClientRepository _clients = Substitute.For<IClientRepository>();
    private readonly ICarRepository _cars = Substitute.For<ICarRepository>();
    private readonly IMechanicRepository _mechanics = Substitute.For<IMechanicRepository>();
    private readonly IWorkTypeRepository _workTypes = Substitute.For<IWorkTypeRepository>();
    private readonly IOrderImportReceiptRepository _receipts = Substitute.For<IOrderImportReceiptRepository>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();

    [Fact]
    public async Task CreateAsync_RejectsCarThatBelongsToAnotherClient()
    {
        var ct = TestContext.Current.CancellationToken;
        var sample = AutoServiceSampleData.Create().Orders[0];
        var input = CreateInput(sample) with { ClientId = sample.Client.Id + 1 };
        _cars.FindAsync(sample.Car.Id, ct).Returns(sample.Car);

        var exception = await Assert.ThrowsAsync<InputValidationException>(() => CreateService().CreateAsync(input, ct));

        Assert.Contains(nameof(OrderInput.CarId), exception.Errors.Keys);
        _orders.DidNotReceive().Add(Arg.Any<Order>());
        await _unitOfWork.DidNotReceive().SaveChangesAsync(ct);
    }

    [Fact]
    public async Task CreateAsync_RejectsDuplicateWorkTypesBeforeLookingUpReferences()
    {
        var ct = TestContext.Current.CancellationToken;
        var sample = AutoServiceSampleData.Create().Orders[0];
        var workType = sample.WorkTypes[0];
        var input = CreateInput(sample) with { WorkTypeIds = [workType.Id, workType.Id] };

        var exception = await Assert.ThrowsAsync<InputValidationException>(() => CreateService().CreateAsync(input, ct));

        Assert.Contains(nameof(OrderInput.WorkTypeIds), exception.Errors.Keys);
        await _cars.DidNotReceive().FindAsync(Arg.Any<int>(), ct);
        await _unitOfWork.DidNotReceive().SaveChangesAsync(ct);
    }

    [Fact]
    public async Task CreateAsync_SavesOrderWithResolvedReferencesAndUtcDates()
    {
        var ct = TestContext.Current.CancellationToken;
        var sample = AutoServiceSampleData.Create().Orders[0];
        var input = CreateInput(sample) with
        {
            ReceiptDate = new DateTimeOffset(2026, 9, 5, 12, 0, 0, TimeSpan.FromHours(3))
        };
        _cars.FindAsync(sample.Car.Id, ct).Returns(sample.Car);
        _clients.FindAsync(sample.Client.Id, ct).Returns(sample.Client);
        _mechanics.FindAsync(sample.Mechanic.Id, ct).Returns(sample.Mechanic);
        _workTypes.FindManyAsync(input.WorkTypeIds, ct).Returns(sample.WorkTypes);
        Order? saved = null;
        _orders.When(repository => repository.Add(Arg.Any<Order>())).Do(call => saved = call.Arg<Order>());

        var result = await CreateService().CreateAsync(input, ct);

        Assert.NotNull(saved);
        Assert.Same(sample.Car, saved.Car);
        Assert.Same(sample.Client, saved.Client);
        Assert.Same(sample.Mechanic, saved.Mechanic);
        Assert.Equal(sample.WorkTypes, saved.WorkTypes);
        Assert.Equal(new DateTime(2026, 9, 5, 9, 0, 0, DateTimeKind.Utc), saved.ReceiptDate);
        Assert.Equal(TimeSpan.Zero, result.ReceiptDate.Offset);
        await _unitOfWork.Received(1).SaveChangesAsync(ct);
    }

    private IOrderService CreateService()
    {
        return new OrderService(_orders, _clients, _cars, _mechanics, _workTypes, _receipts, _unitOfWork);
    }

    private static OrderInput CreateInput(Order order)
    {
        return new()
        {
            CarId = order.Car.Id,
            ClientId = order.Client.Id,
            MechanicId = order.Mechanic.Id,
            WorkTypeIds = [.. order.WorkTypes.Select(workType => workType.Id)],
            ReceiptDate = new DateTimeOffset(2026, 9, 5, 9, 0, 0, TimeSpan.Zero)
        };
    }
}
