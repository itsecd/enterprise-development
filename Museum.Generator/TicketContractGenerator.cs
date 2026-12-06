using Bogus;
using Microsoft.Extensions.Options;
using Museum.Contracts.Messages;
using Museum.Shared;

namespace Museum.Generator;

/// <summary>
/// Создаёт случайные контракты билетов с помощью Bogus
/// </summary>
public sealed class TicketContractGenerator(IOptions<GeneratorOptions> options)
{
    private static readonly decimal[] AdultPrices = [500m, 600m];
    private static readonly decimal[] ConcessionPrices = [250m, 300m];

    private readonly Faker _faker = new("ru");
    private readonly GeneratorOptions _options = options.Value;

    /// <summary>
    /// Создаёт один контракт билета со случайными данными посетителя
    /// </summary>
    public TicketContract Generate()
    {
        var gender = _faker.PickRandom<Bogus.DataSets.Name.Gender>();
        var type = _faker.PickRandom<TicketType>();
        var prices = type == TicketType.Adult ? AdultPrices : ConcessionPrices;

        return new TicketContract
        {
            TourId = _faker.Random.Int(_options.MinTourId, _options.MaxTourId),
            VisitorFullName = $"{_faker.Name.LastName(gender)} {_faker.Name.FirstName(gender)}",
            VisitorPhone = _faker.Random.ReplaceNumbers("+7##########"),
            VisitorBirthDate = _faker.Date
                .Between(DateTime.Today.AddYears(-80), DateTime.Today.AddYears(-6))
                .Date,
            Type = type,
            Price = _faker.PickRandom(prices)
        };
    }
}
