using Bogus;
using BeautySalon.Contracts.Dto;

namespace BeautySalon.Generator;

/// <summary>
/// Создаёт правдоподобные записи на приём без ссылок на серверные проекты.
/// </summary>
public sealed class AppointmentFactory
{
    private readonly Faker<AppointmentEditDto> _faker;
    private readonly HashSet<(int MasterId, DateTime DateTime)> _schedule = [];

    /// <summary>
    /// Инициализирует генератор указанными идентификаторами и зерном.
    /// </summary>
    /// <param name="options">Настройки генерации.</param>
    public AppointmentFactory(GeneratorOptions options)
    {
        _faker = new Faker<AppointmentEditDto>()
            .UseSeed(options.Seed)
            .CustomInstantiator(faker => new AppointmentEditDto
            {
                ClientId = faker.PickRandom(options.ClientIds),
                MasterId = faker.PickRandom(options.MasterIds),
                ServiceId = faker.PickRandom(options.ServiceIds),
                DateTime = CreateAppointmentTime(faker),
                IsRegularClient = faker.Random.Bool(0.35f)
            });
    }

    /// <summary>
    /// Генерирует запись, не занимающую уже выбранное время того же мастера.
    /// </summary>
    /// <returns>Новый контракт записи на приём.</returns>
    public AppointmentEditDto Next()
    {
        while (true)
        {
            var appointment = _faker.Generate();
            if (_schedule.Add((appointment.MasterId, appointment.DateTime)))
            {
                return appointment;
            }
        }
    }

    /// <summary>
    /// Генерирует заданное количество записей.
    /// </summary>
    /// <param name="count">Количество записей.</param>
    /// <returns>Список контрактов.</returns>
    public IReadOnlyList<AppointmentEditDto> Generate(int count) =>
        [.. Enumerable.Range(0, count).Select(_ => Next())];

    private static DateTime CreateAppointmentTime(Faker faker)
    {
        var date = faker.Date.Between(DateTime.Today.AddDays(1), DateTime.Today.AddDays(31));
        return new DateTime(
            date.Year,
            date.Month,
            date.Day,
            faker.Random.Int(9, 17),
            faker.Random.Bool() ? 30 : 0,
            0,
            DateTimeKind.Unspecified);
    }
}
