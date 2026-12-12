using Confluent.Kafka;

namespace Vet.Generator.Kafka.Infrastructure.Serializers;

/// <summary>
/// Сериализатор ключа сообщения Kafka
/// </summary>
public sealed class VetKeySerializer : ISerializer<int>
{
    /// <summary>
    /// Сериализует идентификатор в массив байт
    /// </summary>
    /// <param name="data">Идентификатор ветеринара</param>
    /// <param name="context">Контекст сериализации</param>
    /// <returns>Массив байт ключа</returns>
    public byte[] Serialize(int data, SerializationContext context) =>
        BitConverter.GetBytes(data);
}
