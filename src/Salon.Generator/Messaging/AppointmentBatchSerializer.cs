using System.Text.Json;
using Confluent.Kafka;
using Salon.Contracts.Dtos;

namespace Salon.Generator.Messaging;

/// <summary>
/// Превращает пачку записей в JSON для записи в сообщение Kafka
/// </summary>
public class AppointmentBatchSerializer : ISerializer<IList<CreateAppointmentDto>>
{
    /// <summary>
    /// Записывает пачку записей в виде массива байт с текстом JSON
    /// </summary>
    /// <param name="data">Пачка записей</param>
    /// <param name="context">Сведения о сообщении и топике, здесь не используются</param>
    /// <returns>Массив байт для значения сообщения</returns>
    public byte[] Serialize(IList<CreateAppointmentDto> data, SerializationContext context) =>
        JsonSerializer.SerializeToUtf8Bytes(data);
}
