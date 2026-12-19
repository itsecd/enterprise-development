using AutoService.Contracts.Dto;
using AutoService.Generator.ReferenceData;
using Bogus;

namespace AutoService.Generator.Generation;

/// <summary>
/// Генерирует заказы по правилам автосервиса: механик выполняет только работы своей специализации,
/// дата выдачи не раньше даты приёма и не позже текущего момента
/// </summary>
public class OrderFaker
{
    /// <summary>
    /// Максимальный возраст заказа в днях
    /// </summary>
    private const int MaxOrderAgeDays = 30;

    /// <summary>
    /// Наибольшее число видов работ в заказе
    /// </summary>
    private const int MaxWorkTypesPerOrder = 3;

    /// <summary>
    /// Доля заказов, по которым автомобиль уже выдан
    /// </summary>
    private const float IssuedShare = 0.6f;

    /// <summary>
    /// Генерирует заказы
    /// </summary>
    /// <param name="data">Автомобили, механики и виды работ, на которые можно ссылаться</param>
    /// <param name="count">Сколько заказов создать</param>
    /// <param name="now">Текущий момент: ни одна дата заказа не позже него</param>
    /// <returns>Заказы или пустой список, если не из чего их собрать</returns>
    public IReadOnlyList<OrderEditDto> Generate(ReferenceDataSnapshot data, int count, DateTimeOffset now)
    {
        var workTypesByCategory = data.WorkTypes
            .GroupBy(workType => workType.Category)
            .ToDictionary(group => group.Key, group => group.ToList());

        // Механик без подходящих видов работ не может выполнить ни одного заказа
        var mechanics = data.Mechanics
            .Where(mechanic => workTypesByCategory.ContainsKey(mechanic.Specialization))
            .ToList();

        if (count <= 0 || data.Cars.Count == 0 || mechanics.Count == 0)
        {
            return [];
        }

        var faker = new Faker<OrderEditDto>()
            .RuleFor(order => order.CarId, f => f.PickRandom<CarDto>(data.Cars).Id)
            .Rules((f, order) =>
            {
                var mechanic = f.PickRandom(mechanics);
                var suitableWorkTypes = workTypesByCategory[mechanic.Specialization];
                var workTypeCount = f.Random.Int(1, Math.Min(MaxWorkTypesPerOrder, suitableWorkTypes.Count));

                order.MechanicId = mechanic.Id;
                order.WorkTypeIds = [.. f.PickRandom(suitableWorkTypes, workTypeCount).Select(workType => workType.Id)];

                order.ReceivedAt = f.Date.BetweenOffset(now.AddDays(-MaxOrderAgeDays), now);
                order.IssuedAt = f.Random.Bool(IssuedShare)
                    ? f.Date.BetweenOffset(order.ReceivedAt, now)
                    : null;
            });

        return faker.Generate(count);
    }
}
