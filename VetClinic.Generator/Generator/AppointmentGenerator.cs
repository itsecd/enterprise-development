using Bogus;
using VetClinic.Application.Contracts.Appointments;
using VetClinic.Domain.Shared.Enums;

namespace VetClinic.Generator.Generator;
/// <summary>
/// Генератор случайных записей на приём
/// </summary>
public class AppointmentGenerator
{

    private readonly Faker<AppointmentCreateUpdateDto> _faker = new Faker<AppointmentCreateUpdateDto>("ru")
        .CustomInstantiator(f => new AppointmentCreateUpdateDto(
            DateTime: DateTime.Now.AddMonths(f.Random.Int(-6, 6)).AddDays(f.Random.Int(-15, 15)).AddHours(f.Random.Int(-12, 12)).AddMinutes(f.Random.Int(-30, 30)),
            RoomNumber: f.PickRoomNumber(),
            Diagnosis: f.PickDiagnosis(),
            RepeatVisitIndicator: f.PickRandom<RepeatVisitIndicator>(),
            PetId: f.Random.Int(1, 16),
            VetId: f.Random.Int(1, 10),
            ServiceId: f.Random.Int(1, 10)
        ));
    /// <summary>
    /// Функция, которая создаёт список правдоподобных записей на приём</summary>
    /// <param name="count">число генерируемых записей</param>
    /// <returns>Список записей на приём</returns>
    public List<AppointmentCreateUpdateDto> Generate(int count) => _faker.Generate(count);
}
