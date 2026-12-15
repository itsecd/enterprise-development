using System.Text.Json;
using System.Text.Json.Serialization;

namespace CarWash.Contracts.Messaging;

/// <summary>
/// Преобразование контракта заказа в байты сообщения и обратно (JSON).
/// Используется и генератором, и сервером, чтобы формат гарантированно совпадал
/// </summary>
public static class OrderContractSerializer
{
    private static readonly JsonSerializerOptions _options = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    /// <summary>
    /// Превращает контракт в байты JSON
    /// </summary>
    /// <param name="contract">Контракт заказа</param>
    /// <returns>Тело сообщения</returns>
    public static byte[] Serialize(OrderContract contract)
        => JsonSerializer.SerializeToUtf8Bytes(contract, _options);

    /// <summary>
    /// Восстанавливает контракт из байтов JSON
    /// </summary>
    /// <param name="data">Тело сообщения</param>
    /// <returns>Контракт заказа</returns>
    /// <exception cref="JsonException">Тело сообщения не является корректным контрактом</exception>
    public static OrderContract Deserialize(ReadOnlySpan<byte> data)
        => JsonSerializer.Deserialize<OrderContract>(data, _options)
            ?? throw new JsonException("Сообщение не содержит контракт заказа");
}
