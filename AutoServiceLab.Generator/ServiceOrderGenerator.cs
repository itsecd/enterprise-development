using AutoServiceLab.Application.Contracts.Dtos.ServiceOrders;
using Bogus;

namespace AutoServiceLab.Generator;

/// <summary>
/// Генератор случайных заказов автосервиса
/// </summary>
public class ServiceOrderGenerator
{
    /// <summary>
    /// Генерирует заданное количество заказов на основе идентификаторов клиентов и автомобилей
    /// </summary>
    /// <param name="clientIds">Идентификаторы клиентов</param>
    /// <param name="carIds">Идентификаторы автомобилей</param>
    /// <param name="count">Количество заказов</param>
    /// <returns>Список сгенерированных заказов</returns>
    public static List<ServiceOrderCreateUpdateDto> Generate(
        IEnumerable<int> clientIds,
        IEnumerable<int> carIds,
        int count)
    {
        ArgumentNullException.ThrowIfNull(clientIds);
        ArgumentNullException.ThrowIfNull(carIds);

        ArgumentOutOfRangeException.ThrowIfNegative(count);

        var clients = clientIds.Distinct().ToArray();
        var cars = carIds.Distinct().ToArray();

        if (count > 0 && clients.Length == 0)
        {
            throw new ArgumentException(
                "Список клиентов не должен быть пустым.",
                nameof(clientIds));
        }

        if (count > 0 && cars.Length == 0)
        {
            throw new ArgumentException(
                "Список автомобилей не должен быть пустым.",
                nameof(carIds));
        }

        var faker = new Faker("ru");
        var orders = new List<ServiceOrderCreateUpdateDto>();

        for (var i = 0; i < count; i++)
        {
            orders.Add(new ServiceOrderCreateUpdateDto(
                ClientId: faker.PickRandom(clients),
                CarId: faker.PickRandom(cars),
                IssueDate: faker.Date.Between(
                    DateTime.UtcNow.AddMonths(-6),
                    DateTime.UtcNow)
            ));
        }

        return orders;
    }
}
