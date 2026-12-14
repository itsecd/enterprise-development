using System.Net.Http.Json;
using Bogus;
using CarWash.Contracts.Requests;
using CarWash.Contracts.Responses;
using Microsoft.Extensions.Options;

namespace CarWash.Generator;

/// <summary>
/// Формирует заказ для свободного бокса по актуальным справочникам автомойки.
/// </summary>
internal sealed class OrderGenerator(HttpClient api, IOptions<GeneratorOptions> options)
{
    private readonly int _boxCount = options.Value.BoxCount;
    private readonly List<OrderRequest> _pending = [];
    private readonly Faker _faker = new();

    /// <summary>
    /// Учитывает отправленный заказ до его появления в ответе API.
    /// </summary>
    public void MarkSent(OrderRequest order) => _pending.Add(order);

    /// <summary>
    /// Выбирает автомобиль вместе с его владельцем. Если свободных мест нет, заказ не создаётся.
    /// </summary>
    public async Task<OrderRequest?> GenerateAsync(CancellationToken cancellationToken)
    {
        var orders = await api.GetFromJsonAsync<OrderResponse[]>("api/orders", cancellationToken) ?? [];
        var active = orders.Where(order => order.IsInProgress).ToArray();
        _pending.RemoveAll(sent => active.Any(order => order.BoxNumber == sent.BoxNumber && order.CarId == sent.CarId));
        var services = await api.GetFromJsonAsync<WashServiceResponse[]>("api/wash-services", cancellationToken) ?? [];
        var now = DateTime.UtcNow;
        _pending.RemoveAll(sent => !services.Any(service => service.Id == sent.WashServiceId
            && (now - sent.StartTime).TotalMinutes < service.DurationMinutes));

        var busy = active.Select(order => (order.BoxNumber, order.CarId))
            .Concat(_pending.Select(order => (order.BoxNumber, order.CarId))).ToArray();
        var boxes = Enumerable.Range(1, _boxCount).Except(busy.Select(order => order.BoxNumber)).ToArray();
        if (boxes.Length == 0 || services.Length == 0)
            return null;

        var cars = await api.GetFromJsonAsync<CarResponse[]>("api/cars", cancellationToken) ?? [];
        var availableCars = cars.ExceptBy(busy.Select(order => order.CarId), car => car.Id).ToArray();
        if (availableCars.Length == 0)
            return null;

        var car = _faker.PickRandom(availableCars);
        return new Faker<OrderRequest>()
            .RuleFor(order => order.CustomerId, car.CustomerId)
            .RuleFor(order => order.CarId, car.Id)
            .RuleFor(order => order.WashServiceId, faker => faker.PickRandom(services).Id)
            .RuleFor(order => order.StartTime, _ => DateTime.UtcNow)
            .RuleFor(order => order.BoxNumber, faker => faker.PickRandom(boxes))
            .Generate();
    }
}
