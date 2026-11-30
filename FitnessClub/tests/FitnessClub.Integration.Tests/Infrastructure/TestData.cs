using System.Globalization;
using FitnessClub.Contracts.Dtos.Edit;
using FitnessClub.Shared.Enums;

namespace FitnessClub.Integration.Tests.Infrastructure;

/// <summary>
/// Создаёт уникальные корректные данные для интеграционных тестов.
/// </summary>
public static class TestData
{
    /// <summary>
    /// Идентификатор зала кроссфита в начальных данных.
    /// </summary>
    public const int CrossFitHallId = 5;

    /// <summary>
    /// Создаёт данные зала с уникальным названием.
    /// </summary>
    public static HallEditDto CreateHall() =>
        new() { Name = $"Тестовый зал {Guid.NewGuid():N}" };

    /// <summary>
    /// Создаёт данные специализации с уникальным названием.
    /// </summary>
    public static SpecializationEditDto CreateSpecialization() =>
        new() { Name = $"Тестовая специализация {Guid.NewGuid():N}" };

    /// <summary>
    /// Создаёт корректные данные клиента с уникальными паспортом и именем.
    /// </summary>
    public static ClientEditDto CreateClient() =>
        new()
        {
            PassportNumber = CreatePassportNumber(),
            FullName = $"Тестовый клиент {Guid.NewGuid():N}",
            Gender = Gender.Female,
            BirthDate = new DateOnly(1990, 1, 1),
            PhoneNumber = "+7 900 000-00-00",
            SubscriptionStart = new DateOnly(2026, 1, 1),
            SubscriptionEnd = new DateOnly(2030, 1, 1)
        };

    /// <summary>
    /// Создаёт корректные данные тренера с уникальными паспортом и именем.
    /// </summary>
    public static TrainerEditDto CreateTrainer(int specializationId) =>
        new()
        {
            PassportNumber = CreatePassportNumber(),
            FullName = $"Тестовый тренер {Guid.NewGuid():N}",
            Gender = Gender.Male,
            BirthDate = new DateOnly(1990, 1, 1),
            PhoneNumber = "+7 900 000-00-01",
            Experience = 5,
            SpecializationId = specializationId
        };

    private static string CreatePassportNumber()
    {
        var digits = Random.Shared
            .NextInt64(10_000_000_000)
            .ToString("D10", CultureInfo.InvariantCulture);
        return $"{digits[..4]} {digits[4..]}";
    }
}
