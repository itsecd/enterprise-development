using Microsoft.Extensions.Options;
using Museum.Generator;
using Museum.Shared;

namespace Museum.Tests;

/// <summary>
/// Проверяет генерацию контрактов билетов
/// </summary>
public sealed class TicketContractGeneratorTests
{
    /// <summary>
    /// Проверяет ID экскурсии, данные посетителя и цену билета
    /// </summary>
    [Fact]
    public void Generate_UsesConfiguredTourAndSetsTicketData()
    {
        var options = Options.Create(new GeneratorOptions
        {
            MinTourId = 7,
            MaxTourId = 7
        });
        var generator = new TicketContractGenerator(options);

        var ticket = generator.Generate();

        Assert.Equal(7, ticket.TourId);
        Assert.False(string.IsNullOrWhiteSpace(ticket.VisitorFullName));
        Assert.Matches(@"^\+7[0-9]{10}$", ticket.VisitorPhone);

        decimal[] expectedPrices = ticket.Type == TicketType.Adult
            ? [500m, 600m]
            : [250m, 300m];
        Assert.Contains(ticket.Price, expectedPrices);
    }
}
