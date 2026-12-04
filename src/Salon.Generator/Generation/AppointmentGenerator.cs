using Bogus;
using Salon.Contracts.Dtos;

namespace Salon.Generator.Generation;

/// <summary>
/// Генератор случайных записей клиентов на услуги для отправки на сервер
/// </summary>
public static class AppointmentGenerator
{
    /// <summary>
    /// Правила заполнения записи. В начальных данных сервера клиенты, мастера и услуги нумеруются с 1 до 10.
    /// Диапазоны взяты чуть шире, чтобы часть записей ссылалась на несуществующие объекты
    /// и сервер отклонял их при проверке
    /// </summary>
    private static readonly Faker<CreateAppointmentDto> _faker = new Faker<CreateAppointmentDto>()
        .RuleFor(appointment => appointment.StartTime, faker => DateTime.Today
            .AddDays(faker.Random.Int(1, 30))
            .AddHours(faker.Random.Int(9, 19))
            .AddMinutes(faker.Random.Bool() ? 0 : 30))
        .RuleFor(appointment => appointment.ClientId, faker => SeedIds.Client(faker.Random.Int(1, 11)))
        .RuleFor(appointment => appointment.MasterId, faker => SeedIds.Master(faker.Random.Int(1, 11)))
        .RuleFor(appointment => appointment.ServiceId, faker => SeedIds.Service(faker.Random.Int(1, 11)))
        .RuleFor(appointment => appointment.IsRegular, faker => faker.Random.Bool());

    /// <summary>
    /// Создаёт заданное количество случайных записей
    /// </summary>
    /// <param name="count">Количество записей</param>
    /// <returns>Список сгенерированных записей</returns>
    public static IList<CreateAppointmentDto> Generate(int count) => _faker.Generate(count);
}
