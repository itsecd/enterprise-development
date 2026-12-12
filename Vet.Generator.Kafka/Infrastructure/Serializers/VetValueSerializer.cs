using Confluent.Kafka;
using System.Text.Json;
using Vet.Contracts.Dtos;

namespace Vet.Generator.Kafka.Infrastructure.Serializers;

/// <summary>
/// Сериализатор пакета записей на приём
/// </summary>
public sealed class VetValueSerializer : ISerializer<IList<AppointmentCreateUpdateDto>>
{
    /// <summary>
    /// Сериализует пакет записей в JSON
    /// </summary>
    /// <param name="data">Пакет записей на приём</param>
    /// <param name="context">Контекст сериализации</param>
    /// <returns>Массив байт JSON</returns>
    public byte[] Serialize(IList<AppointmentCreateUpdateDto> data, SerializationContext context) =>
        JsonSerializer.SerializeToUtf8Bytes(data);
}
