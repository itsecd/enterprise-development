using VetClinic.Domain.Models;

namespace VetClinic.Tests;

/// <summary>
/// Unit тесты аналитических запросов ветеринарной клиники
/// </summary>
public class Tests(DataSid data) : IClassFixture<DataSid>
{
    /// <summary>
    /// Все ветеринары, специализирующиеся на выбранном виде животных
    /// </summary>
    [Theory]
    [InlineData(AnimalSpecies.Dog, new[] { 1, 10 })]
    [InlineData(AnimalSpecies.Cat, new[] { 9 })]
    [InlineData(AnimalSpecies.Bird, new[] { 5, 7 })]
    [InlineData(AnimalSpecies.Rabbit, new int[0])]
    [InlineData(AnimalSpecies.Hamster, new[] { 8 })]
    public void GetVetsBySpecies(AnimalSpecies species, int[] expectedIds)
    {
        var result = data.Veterinarians
            .Where(v => v.Specialization?.FocusSpecies == species)
            .Select(v => v.VeterinarianId)
            .OrderBy(id => id)
            .ToList();

        Assert.Equal(expectedIds.OrderBy(id => id), result);
    }

    /// <summary>
    /// Все питомцы, записанные на прием к указанному врачу, упорядоченные по кличке
    /// </summary>
    [Theory]
    [InlineData(1, new[] { "Гиена", "Рокки", "Цыган", "Шквал" })]
    [InlineData(6, new[] { "Кузя", "Шквал" })]
    public void GetPetsByVetOrderedByPetName(int vetId, string[] expectedPetNames)
    {
        var result = data.Appointments
            .Where(a => a.Veterinarian?.VeterinarianId == vetId && a.Pet is not null)
            .Select(a => a.Pet!)
            .DistinctBy(p => p.PetId)
            .OrderBy(p => p.PetName)
            .Select(p => p.PetName)
            .ToList();

        Assert.Equal(expectedPetNames, result);
    }

    /// <summary>
    /// Количество повторных приемов выбранной породы животного
    /// </summary>
    [Theory]
    [InlineData(1, 2)] // Такса: приёмы 1 и 8 (IsRepeat = true)
    [InlineData(3, 1)] // Мопс: приём 2 (IsRepeat = true)
    [InlineData(4, 0)] // Сфинкс: повторных нет
    public void GetRepeatAppointmentCountByBreed(int breedId, int expectedCount)
    {
        var result = data.Appointments
            .Count(a => a.IsRepeat && a.Pet?.Breed?.BreedId == breedId);

        Assert.Equal(expectedCount, result);
    }

    /// <summary>
    /// Владельцы, у которых больше одного питомца, упорядоченные по ФИО
    /// </summary>
    [Fact]
    public void GetOwnersWithMultiplePets()
    {
        var expectedIds = new[] { 2, 3, 1 }; // Аверина, Дорохов, Щербаков

        var result = data.Owners
            .Where(o => o.Pets.Count > 1)
            .OrderBy(o => o.OwnerFullName)
            .Select(o => o.OwnerId)
            .ToList();

        Assert.Equal(expectedIds, result);
    }

    /// <summary>
    /// Приемы за выбранный месяц в выбранном кабинете
    /// </summary>
    [Theory]
    // 2026
    [InlineData("12", 2026, 6, new[] { 1, 2, 3})]
    [InlineData("7",  2026, 6, new[] { 4, 5 })]
    [InlineData("3",  2026, 6, new[] { 6, 7 })]
    [InlineData("12", 2025, 5, new[] { 8, 9 })]
    [InlineData("7",  2024, 4, new[] { 10, 11 })]
    public void GetAppointmentsByRoomAndMonth(string room, int year, int month, int[] expectedIds)
    {
        var result = data.Appointments
            .Where(a => a.OfficeNumber == room
                     && a.AppointmentDateTime.Year == year
                     && a.AppointmentDateTime.Month == month)
            .Select(a => a.AppointmentId)
            .OrderBy(id => id)
            .ToList();

        Assert.Equal(expectedIds.OrderBy(id => id), result);
    }
}