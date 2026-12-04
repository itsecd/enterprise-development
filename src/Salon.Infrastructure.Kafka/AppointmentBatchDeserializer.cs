using System.Text.Json;
using Confluent.Kafka;
using Salon.Contracts.Dtos;

namespace Salon.Infrastructure.Kafka;

/// <summary>
/// Превращает JSON из сообщения Kafka обратно в пачку записей
/// </summary>
public class AppointmentBatchDeserializer : IDeserializer<IList<CreateAppointmentDto>>
{
    /// <summary>
    /// Читает пачку записей из массива байт с текстом JSON
    /// </summary>
    /// <param name="data">Содержимое сообщения</param>
    /// <param name="isNull">Признак того, что сообщение пришло без содержимого</param>
    /// <param name="context">Сведения о сообщении и топике, здесь не используются</param>
    /// <returns>Пачка записей, пустая для сообщения без содержимого</returns>
    public IList<CreateAppointmentDto> Deserialize(ReadOnlySpan<byte> data, bool isNull, SerializationContext context) =>
        isNull ? [] : JsonSerializer.Deserialize<IList<CreateAppointmentDto>>(data) ?? [];
}
