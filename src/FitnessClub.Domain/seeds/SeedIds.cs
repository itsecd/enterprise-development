namespace FitnessClub.Domain.Seeds;

/// <summary>
/// Детерминированные идентификаторы сид-данных фитнес-клуба.
/// Используются как сидером <see cref="ClubDataSeeder"/>, так и сервисом
/// генерации контрактов, чтобы сгенерированные записи ссылалась на
/// реально существующих клиентов и тренеров.
/// </summary>
public static class SeedIds
{
    /// <summary>Формирует воспроизводимый <see cref="Guid"/> по порядковому номеру.</summary>
    /// <param name="n">Номер идентификатора в едином пространстве значений.</param>
    /// <returns>Детерминированный Guid вида <c>35a00000-0000-4000-8000-{n:D12}</c>.</returns>
    public static Guid G(int n) => Guid.Parse($"35a00000-0000-4000-8000-{n:D12}");

    /// <summary>Идентификаторы всех сид-клиентов (диапазон 100..111).</summary>
    public static IReadOnlyList<Guid> Clients { get; } = Enumerable.Range(100, 12).Select(G).ToArray();

    /// <summary>Идентификаторы всех сид-тренеров (диапазон 200..211).</summary>
    public static IReadOnlyList<Guid> Trainers { get; } = Enumerable.Range(200, 12).Select(G).ToArray();
}
