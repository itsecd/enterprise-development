using Vet.Contracts.Dtos;
using Vet.Contracts.Enums;

namespace Vet.Client.Models;

/// <summary>Столбцы журнала, справочников и результатов аналитики</summary>
internal static class VetTables
{
    /// <summary>Столбцы списка владельцев</summary>
    public static readonly TableColumn<OwnerDto>[] Owners =
    [
        new("№", item => item.Id.ToString()),
        new("ФИО", item => item.FullName),
        new("Телефон", item => item.PhoneNumber),
        new("Адрес", item => item.Address)
    ];

    /// <summary>Столбцы списка пород</summary>
    public static readonly TableColumn<BreedDto>[] Breeds =
    [
        new("№", item => item.Id.ToString()),
        new("Название", item => item.Name),
        new("Вид", item => SpeciesName(item.Species))
    ];

    /// <summary>Столбцы списка специализаций</summary>
    public static readonly TableColumn<SpecializationDto>[] Specializations =
    [
        new("№", item => item.Id.ToString()),
        new("Название", item => item.Name),
        new("Виды животных", item => string.Join(", ", item.Species.Select(SpeciesName)))
    ];

    /// <summary>Столбцы списка питомцев</summary>
    public static readonly TableColumn<PetDto>[] Pets =
    [
        new("№", item => item.Id.ToString()),
        new("Кличка", item => item.Name),
        new("Вид", item => SpeciesName(item.Species)),
        new("Порода", item => item.Breed.Name),
        new("Владелец", item => item.Owner.FullName),
        new("Дата рождения", item => item.BirthDate?.ToString("dd.MM.yyyy")),
        new("Вес, кг", item => item.BodyWeight?.ToString("0.##"))
    ];

    /// <summary>Столбцы списка ветеринаров</summary>
    public static readonly TableColumn<VeterinarianDto>[] Veterinarians =
    [
        new("№", item => item.Id.ToString()),
        new("ФИО", item => item.FullName),
        new("Специализация", item => item.Specialization.Name),
        new("Паспорт", item => item.PassportNumber),
        new("Год рождения", item => item.BirthYear.ToString()),
        new("Стаж, лет", item => item.WorkExperience.ToString())
    ];

    /// <summary>Столбцы журнала приёмов</summary>
    public static readonly TableColumn<AppointmentDto>[] Appointments =
    [
        new("№", item => item.Id.ToString()),
        new("Дата и время", item => item.AppointmentDateTime.ToString("dd.MM.yyyy HH:mm")),
        new("Питомец", item => item.Pet.Name),
        new("Ветеринар", item => item.Veterinarian.FullName),
        new("Кабинет", item => item.RoomNumber.ToString()),
        new("Приём", item => item.IsRepeat ? "Повторный" : "Первичный")
    ];

    /// <summary>Возвращает название вида животного</summary>
    /// <param name="species">Вид животного</param>
    /// <returns>Название на русском языке</returns>
    public static string SpeciesName(Species species) => species switch
    {
        Species.Cat => "Кошка",
        Species.Dog => "Собака",
        Species.Bird => "Птица",
        Species.Hamster => "Хомяк",
        Species.Mouse => "Мышь",
        Species.Rabbit => "Кролик",
        Species.Turtle => "Черепаха",
        _ => species.ToString()
    };
}
