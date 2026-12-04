using Confluent.Kafka;

namespace Vet.Infrastructure.Kafka;

/// <summary>
/// Десериализатор ключа Kafka с идентификатором ветеринара
/// </summary>
public sealed class VetKeyDeserializer : IDeserializer<int>
{
    /// <summary>
    /// Преобразует байты ключа в идентификатор ветеринара
    /// </summary>
    /// <param name="data">Байты ключа</param>
    /// <param name="isNull">Признак отсутствия ключа</param>
    /// <param name="context">Контекст десериализации</param>
    /// <returns>Идентификатор ветеринара</returns>
    public int Deserialize(ReadOnlySpan<byte> data, bool isNull, SerializationContext context)
    {
        if (isNull || data.Length == 0)
        {
            return 0;
        }

        return BitConverter.ToInt32(data);
    }
}
