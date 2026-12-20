using AutoService.Contracts;
using AutoService.Domain;

namespace AutoService.Application;

internal sealed class OrderService(
    IOrderRepository orders,
    IClientRepository clients,
    ICarRepository cars,
    IMechanicRepository mechanics,
    IWorkTypeRepository workTypes,
    IOrderImportReceiptRepository receipts,
    IUnitOfWork unitOfWork)
    : CrudService<Order, OrderInput, OrderInput, OrderResponse>(orders, unitOfWork), IOrderService
{
    public async Task<bool> ImportAsync(GeneratedOrderMessage message, CancellationToken cancellationToken)
    {
        if (message.MessageId == Guid.Empty)
        {
            throw InputValidation.Invalid(nameof(message.MessageId), "A message identifier is required.");
        }

        if (await receipts.ContainsAsync(message.MessageId, cancellationToken))
        {
            return false;
        }

        if (message.Order is null)
        {
            throw InputValidation.Invalid(nameof(message.Order), "An order is required.");
        }

        InputValidation.Validate(message.Order);
        var order = await CreateEntityAsync(message.Order, cancellationToken);
        orders.Add(order);
        receipts.Add(message.MessageId);
        try
        {
            await SaveAsync(cancellationToken);
        }
        catch (ResourceConflictException)
        {
            // После отката транзакции другая попытка могла уже сохранить сообщение.
            if (await receipts.ContainsAsync(message.MessageId, cancellationToken))
            {
                return false;
            }

            throw;
        }

        return true;
    }

    public async Task UpdateDatesAsync(int id, OrderDatesInput input, CancellationToken cancellationToken)
    {
        ValidateDates(input.ReceiptDate, input.IssueDate);
        var order = await FindRequiredAsync(id, cancellationToken);

        order.ReceiptDate = input.ReceiptDate.UtcDateTime;
        order.IssueDate = input.IssueDate?.UtcDateTime;
        await SaveAsync(cancellationToken);
    }

    protected override OrderResponse ToResponse(Order order) => EntityMapping.ToResponse(order);

    protected override async ValueTask<Order> CreateEntityAsync(OrderInput input, CancellationToken cancellationToken)
    {
        var (client, car, mechanic, works) = await ResolveOrderAsync(input, cancellationToken);

        return new()
        {
            Id = 0,
            Client = client,
            Car = car,
            Mechanic = mechanic,
            WorkTypes = works,
            ReceiptDate = input.ReceiptDate.UtcDateTime,
            IssueDate = input.IssueDate?.UtcDateTime
        };
    }

    protected override async ValueTask UpdateEntityAsync(Order order, OrderInput input, CancellationToken cancellationToken)
    {
        var (client, car, mechanic, works) = await ResolveOrderAsync(input, cancellationToken);

        order.Client = client;
        order.Car = car;
        order.Mechanic = mechanic;
        order.WorkTypes = works;
        order.ReceiptDate = input.ReceiptDate.UtcDateTime;
        order.IssueDate = input.IssueDate?.UtcDateTime;
    }

    private async Task<(Client Client, Car Car, Mechanic Mechanic, IReadOnlyList<WorkType> Works)> ResolveOrderAsync(
        OrderInput input, CancellationToken cancellationToken)
    {
        ValidateDates(input.ReceiptDate, input.IssueDate);

        if (input.WorkTypeIds.Distinct().Count() != input.WorkTypeIds.Length)
        {
            throw InputValidation.Invalid(nameof(input.WorkTypeIds), "Enter work types without duplicates.");
        }

        var car = await cars.FindAsync(input.CarId, cancellationToken);
        if (car is null || car.ClientId != input.ClientId)
        {
            throw InputValidation.Invalid(nameof(input.CarId), "The car must belong to the specified client.");
        }

        var client = await clients.FindAsync(input.ClientId, cancellationToken)
            ?? throw InputValidation.Invalid(nameof(input.ClientId), "Client does not exist.");
        var mechanic = await mechanics.FindAsync(input.MechanicId, cancellationToken)
            ?? throw InputValidation.Invalid(nameof(input.MechanicId), "Mechanic does not exist.");

        var works = await workTypes.FindManyAsync(input.WorkTypeIds, cancellationToken);
        if (works.Count != input.WorkTypeIds.Length)
        {
            throw InputValidation.Invalid(nameof(input.WorkTypeIds), "All work types must exist.");
        }

        return (client, car, mechanic, works);
    }

    private static void ValidateDates(DateTimeOffset receiptDate, DateTimeOffset? issueDate)
    {
        if (receiptDate == default)
        {
            throw InputValidation.Invalid(nameof(OrderInput.ReceiptDate), "A receipt date is required.");
        }

        if (issueDate < receiptDate)
        {
            throw InputValidation.Invalid(nameof(OrderInput.IssueDate), "The issue date must be on or after the receipt date.");
        }
    }
}
