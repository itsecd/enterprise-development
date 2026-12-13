using AutoService.Domain;
using Microsoft.EntityFrameworkCore;

namespace AutoService.Persistence;

internal static class AutoServiceSeedConfiguration
{
    public static void Apply(ModelBuilder modelBuilder)
    {
        var sample = AutoServiceSampleData.Create();

        modelBuilder.Entity<Client>().HasData(sample.Clients.Select(client =>
            new { client.Id, client.FullName, client.Phone }));

        modelBuilder.Entity<Car>().HasData(sample.Cars.Select(car =>
            new { car.Id, car.ClientId, car.GovNumber, car.Brand, car.Model, car.Year }));

        modelBuilder.Entity<Mechanic>().HasData(sample.Mechanics.Select(mechanic =>
            new { mechanic.Id, mechanic.PassportNumber, mechanic.FullName, mechanic.Specialization, mechanic.Experience }));

        modelBuilder.Entity<WorkType>().HasData(sample.WorkTypes.Select(workType =>
            new { workType.Id, workType.Name, workType.Category, workType.Cost, workType.Duration }));

        modelBuilder.Entity<Order>().HasData(sample.Orders.Select(order => new
        {
            order.Id,
            CarId = order.Car.Id,
            ClientId = order.Client.Id,
            MechanicId = order.Mechanic.Id,
            order.ReceiptDate,
            order.IssueDate
        }));

        modelBuilder.SharedTypeEntity<Dictionary<string, object>>("OrderWorkTypes").HasData(
            sample.Orders.SelectMany(order => order.WorkTypes.Select(workType =>
                new { OrderId = order.Id, WorkTypeId = workType.Id })));
    }
}
