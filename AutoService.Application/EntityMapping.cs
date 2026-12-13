using AutoService.Contracts;
using AutoService.Domain;

namespace AutoService.Application;

internal static class EntityMapping
{
    public static ClientResponse ToResponse(Client client)
    {
        return new(client.Id, client.FullName, client.Phone);
    }

    public static CarResponse ToResponse(Car car)
    {
        return new(car.Id, car.ClientId, car.GovNumber, car.Brand, car.Model, car.Year);
    }

    public static MechanicResponse ToResponse(Mechanic mechanic)
    {
        return new(mechanic.Id, mechanic.PassportNumber, mechanic.FullName,
            (SpecializationCode)mechanic.Specialization, mechanic.Experience);
    }

    public static WorkTypeResponse ToResponse(WorkType workType)
    {
        return new(workType.Id, workType.Name, (SpecializationCode)workType.Category,
            workType.Cost, (int)workType.Duration.TotalMinutes);
    }

    public static OrderResponse ToResponse(Order order)
    {
        return new(order.Id, order.Car.Id, order.Client.Id, order.Mechanic.Id,
            [.. order.WorkTypes.Select(workType => workType.Id).Order()],
            AsUtcOffset(order.ReceiptDate), order.IssueDate is { } issueDate ? AsUtcOffset(issueDate) : null);
    }

    public static RepeatClientResponse ToResponse(RepeatClientCount count)
    {
        return new(count.ClientId, count.FullName, count.OrderCount);
    }

    public static FrequentWorkTypeResponse ToResponse(FrequentWorkTypeCount count)
    {
        var workType = ToResponse(count.WorkType);

        return new(workType.Id, workType.Name, workType.Category, workType.Cost,
            workType.DurationMinutes, count.OrderCount);
    }

    private static DateTimeOffset AsUtcOffset(DateTime date)
    {
        return new(DateTime.SpecifyKind(date, DateTimeKind.Utc));
    }
}
