using System.Text;
using System.Text.Json;
using CarWash.Contracts.Messaging;
using CarWash.Shared.Enums;

namespace CarWash.Tests;

/// <summary>
/// Юнит-тесты упаковки контракта заказа в сообщение и обратно
/// </summary>
public class OrderContractSerializerTests
{
    /// <summary>
    /// Контракт после упаковки и распаковки совпадает с исходным, а категория записывается словом
    /// </summary>
    [Fact]
    public void SerializeAndDeserialize_Contract_ReturnsEqualContract()
    {
        var contract = new OrderContract
        {
            ClientFullName = "Тестов Тест Тестович",
            ClientPhone = "+79990000000",
            LicensePlate = "Т123ТТ777",
            CarBrand = "Test Car",
            ServiceName = "Тестовая услуга",
            ServiceCategory = CarCategory.Suv,
            ServicePrice = 999.5m,
            ServiceDurationMinutes = 30,
            StartTime = new DateTime(2026, 12, 1, 12, 30, 0),
            BoxNumber = 3
        };

        var bytes = OrderContractSerializer.Serialize(contract);
        var restored = OrderContractSerializer.Deserialize(bytes);

        Assert.Contains("\"Suv\"", Encoding.UTF8.GetString(bytes));
        Assert.Equal(contract.ClientFullName, restored.ClientFullName);
        Assert.Equal(contract.ClientPhone, restored.ClientPhone);
        Assert.Equal(contract.LicensePlate, restored.LicensePlate);
        Assert.Equal(contract.CarBrand, restored.CarBrand);
        Assert.Equal(contract.ServiceName, restored.ServiceName);
        Assert.Equal(contract.ServiceCategory, restored.ServiceCategory);
        Assert.Equal(contract.ServicePrice, restored.ServicePrice);
        Assert.Equal(contract.ServiceDurationMinutes, restored.ServiceDurationMinutes);
        Assert.Equal(contract.StartTime, restored.StartTime);
        Assert.Equal(contract.BoxNumber, restored.BoxNumber);
    }

    /// <summary>
    /// Сообщение, не являющееся контрактом, вызывает JsonException
    /// </summary>
    [Fact]
    public void Deserialize_InvalidMessage_ThrowsJsonException()
    {
        var data = Encoding.UTF8.GetBytes("это не контракт");

        Assert.ThrowsAny<JsonException>(() => OrderContractSerializer.Deserialize(data));
    }
}
