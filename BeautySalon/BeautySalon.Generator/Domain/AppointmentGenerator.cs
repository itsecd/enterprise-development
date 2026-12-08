using Bogus;
using BeautySalon.Application.Contracts.Appointments;

namespace BeautySalon.Generator.Domain;

/// <summary>
/// Генератор контрактов записей на Bogus
/// </summary>
public static class AppointmentGenerator
{
    /// <summary>
    /// Максимальный идентификатор клиента
    /// </summary>
    private const int MaxClientId = 11;

    /// <summary>
    /// Максимальный идентификатор услуги
    /// </summary>
    private const int MaxServiceId = 11;

    /// <summary>
    /// Максимальный идентификатор мастера
    /// </summary>
    private const int MaxMasterId = 11;

    private static readonly Faker<AppointmentCreateUpdateDto> _faker = new Faker<AppointmentCreateUpdateDto>("ru")
        .CustomInstantiator(f => new AppointmentCreateUpdateDto(
            ClientId: f.Random.Int(1, MaxClientId),
            ServiceId: f.Random.Int(1, MaxServiceId),
            MasterId: f.Random.Int(1, MaxMasterId),
            StartTime: DateTime.Today
                .AddDays(f.Random.Int(0, 30))
                .AddHours(f.Random.Int(9, 19))
                .AddMinutes(f.Random.Int(0, 1) * 30),
            IsRegular: f.Random.Bool()));

    /// <summary>
    /// Генерирует заданное количество контрактов записей
    /// </summary>
    /// <param name="count">Количество записей</param>
    /// <returns>Список сгенерированных записей</returns>
    public static List<AppointmentCreateUpdateDto> Generate(int count) => _faker.Generate(count);
}
