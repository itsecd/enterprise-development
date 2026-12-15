using AutoService.Contracts;
using Bogus;

namespace AutoService.Generator;

internal sealed class OrderFactory(
    IReadOnlyList<CarResponse> cars, IReadOnlyList<MechanicResponse> mechanics, IReadOnlyList<WorkTypeResponse> workTypes,
    DateTimeOffset now)
{
    private readonly Faker _faker = new("ru");
    private readonly ILookup<SpecializationCode, WorkTypeResponse> _workByCategory = workTypes.ToLookup(work => work.Category);

    public IReadOnlyList<GeneratedOrderMessage> CreateBatch(int count)
    {
        var qualified = mechanics.Where(mechanic => _workByCategory.Contains(mechanic.Specialization)).ToList();
        if (cars.Count == 0 || qualified.Count == 0)
        {
            throw new InvalidOperationException("Для генерации нужны автомобили и механики с подходящими видами работ.");
        }

        var result = new List<GeneratedOrderMessage>(count);
        for (var index = 0; index < count; index++)
        {
            var car = _faker.PickRandom<CarResponse>(cars);
            var mechanic = _faker.PickRandom<MechanicResponse>(qualified);
            var available = _workByCategory[mechanic.Specialization].ToArray();
            var workCount = _faker.Random.Int(1, Math.Min(3, available.Length));
            var receiptDate = now.AddDays(-_faker.Random.Int(1, 30)).AddMinutes(-_faker.Random.Int(0, 1439));
            result.Add(new GeneratedOrderMessage
            {
                MessageId = Guid.NewGuid(),
                Order = new OrderInput
                {
                    ClientId = car.ClientId,
                    CarId = car.Id,
                    MechanicId = mechanic.Id,
                    WorkTypeIds = [.. _faker.PickRandom(available, workCount).Select(work => work.Id)],
                    ReceiptDate = receiptDate,
                    IssueDate = _faker.Random.Bool() ? receiptDate.AddMinutes(_faker.Random.Int(30, 240)) : null
                }
            });
        }

        return result;
    }
}
