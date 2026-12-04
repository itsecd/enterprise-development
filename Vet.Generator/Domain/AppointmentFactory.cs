using Bogus;
using Vet.Contracts.Dtos;
using Vet.Generator.Application;

namespace Vet.Generator.Domain;

/// <summary>
/// Генератор контрактов записей на приём
/// </summary>
/// <param name="options">Настройки генерации</param>
public sealed class AppointmentFactory(GeneratorOptions options) : IAppointmentFactory
{
    private readonly Faker<AppointmentCreateUpdateDto> _faker = CreateFaker(options);

    /// <summary>
    /// Создаёт случайную запись на приём
    /// </summary>
    /// <returns>Сгенерированный контракт записи</returns>
    public AppointmentCreateUpdateDto Create() => _faker.Generate();

    private static Faker<AppointmentCreateUpdateDto> CreateFaker(GeneratorOptions options)
    {
        if (options.PetIds.Length == 0 || options.VeterinarianIds.Length == 0)
        {
            throw new InvalidOperationException("Generator must have at least one pet ID and veterinarian ID");
        }

        return new Faker<AppointmentCreateUpdateDto>()
            .CustomInstantiator(faker => new AppointmentCreateUpdateDto(
                faker.PickRandom(options.PetIds),
                faker.PickRandom(options.VeterinarianIds),
                DateTime.UtcNow.AddMinutes(faker.Random.Int(1, 1440)),
                faker.Random.Int(101, 103),
                faker.Random.Bool()));
    }
}
