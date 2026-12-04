using Bogus;
using MuseumSystem.Contracts.Models;
using MuseumSystem.Shared.Enums;

namespace MuseumSystem.Generator.Domain;

/// <summary>
/// Генератор контрактов билетов на основе Bogus
/// </summary>
public static class TicketGenerator
{
    /// <summary>
    /// Генерирует пачку контрактов билетов
    /// </summary>
    /// <param name="count">Размер пачки</param>
    /// <param name="maxExcursionId">Максимальный идентификатор экскурсии</param>
    /// <param name="maxVisitorId">Максимальный идентификатор посетителя</param>
    /// <returns>Коллекция сгенерированных контрактов</returns>
    public static IList<TicketCreateRequest> GenerateBatch(int count, int maxExcursionId, int maxVisitorId)
    {
        var faker = new Faker<TicketCreateRequest>()
            .RuleFor(t => t.ExcursionId, f => f.Random.Int(1, maxExcursionId))
            .RuleFor(t => t.VisitorId, f => f.Random.Int(1, maxVisitorId))
            .RuleFor(t => t.Type, f => f.PickRandom<TicketType>())
            // Цена округляется до 50 руб, чтобы данные выглядели правдоподобно
            .RuleFor(t => t.Price, f => f.Random.Int(4, 50) * 50);

        return faker.Generate(count);
    }
}
