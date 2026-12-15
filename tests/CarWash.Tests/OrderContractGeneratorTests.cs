using System.ComponentModel.DataAnnotations;
using CarWash.Generator;

namespace CarWash.Tests;

/// <summary>
/// Юнит-тесты генератора контрактов заказов
/// </summary>
public class OrderContractGeneratorTests
{
    private const int ClientPoolSize = 3;
    private const int BoxCount = 4;

    private readonly OrderContractGenerator _generator = new(new GeneratorOptions
    {
        ClientPoolSize = ClientPoolSize,
        BoxCount = BoxCount
    });

    /// <summary>
    /// Генератор возвращает ровно столько контрактов, сколько запрошено
    /// </summary>
    /// <param name="count">Запрашиваемое количество контрактов</param>
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(25)]
    public void Generate_GivenCount_ReturnsExactlyThatManyContracts(int count)
    {
        var contracts = _generator.Generate(count).ToList();

        Assert.Equal(count, contracts.Count);
    }

    /// <summary>
    /// Все сгенерированные контракты проходят проверку атрибутов валидации, а номера боксов в допустимых пределах
    /// </summary>
    [Fact]
    public void Generate_ManyContracts_AreValid()
    {
        var contracts = _generator.Generate(200).ToList();

        foreach (var contract in contracts)
        {
            Validator.ValidateObject(contract, new ValidationContext(contract), validateAllProperties: true);
            Assert.InRange(contract.BoxNumber, 1, BoxCount);
        }
    }

    /// <summary>
    /// Клиенты и автомобили повторяются, а один госномер всегда принадлежит одному клиенту
    /// </summary>
    [Fact]
    public void Generate_ManyContracts_ReusesClientsAndCars()
    {
        var contracts = _generator.Generate(100).ToList();

        var clientNames = contracts.Select(c => c.ClientFullName).Distinct().ToList();
        var plates = contracts.Select(c => c.LicensePlate).Distinct().ToList();

        Assert.True(clientNames.Count <= ClientPoolSize);
        Assert.True(plates.Count <= ClientPoolSize * 2);
        Assert.All(
            contracts.GroupBy(c => c.LicensePlate),
            group => Assert.Single(group.Select(c => c.ClientFullName).Distinct()));
    }
}
