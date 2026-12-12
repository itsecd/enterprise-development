using DryCleaning.Domain.Seeds;
using DryCleaning.Generator;

namespace DryCleaning.Tests;

/// <summary>Проверки контрактов генератора.</summary>
public sealed class OrderGeneratorTests
{
    /// <summary>Проверяет ссылки на начальные записи и срок обработки.</summary>
    [Fact]
    public void GeneratedOrdersReferenceSeededClientsAndItems()
    {
        var seeds = new TestData();
        var generator = new OrderGenerator();
        for (var i = 0; i < 100; i++)
        {
            var order = generator.Next();
            Assert.Contains(seeds.Clients, client => client.ClientId == order.ClientId);
            Assert.Contains(seeds.Items, item => item.ItemId == order.ItemId);
            Assert.InRange(order.ProcessingDays, 1, 14);
        }
    }
}
