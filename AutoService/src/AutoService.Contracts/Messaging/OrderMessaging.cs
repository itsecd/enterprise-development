using System.Text.Json;

namespace AutoService.Contracts.Messaging;

/// <summary>
/// Соглашения обмена заказами между генератором и сервером через NATS JetStream.
/// В каждом сообщении один заказ <see cref="Dto.OrderEditDto"/> в JSON
/// </summary>
public static class OrderMessaging
{
    /// <summary>
    /// Поток JetStream, в котором хранятся сообщения с заказами
    /// </summary>
    public const string StreamName = "AUTOSERVICE_ORDERS";

    /// <summary>
    /// Тема сообщений с заказами
    /// </summary>
    public const string Subject = "autoservice.orders";

    /// <summary>
    /// Сколько поток хранит сообщения. Подтверждение сообщения его не удаляет
    /// </summary>
    public static TimeSpan StreamMaxAge { get; } = TimeSpan.FromDays(7);

    /// <summary>
    /// Настройки JSON для сообщений: одинаковые у отправителя и получателя
    /// </summary>
    public static JsonSerializerOptions SerializerOptions { get; } = new(JsonSerializerDefaults.Web);
}
