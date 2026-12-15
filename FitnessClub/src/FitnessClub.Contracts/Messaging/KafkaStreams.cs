namespace FitnessClub.Contracts.Messaging;

/// <summary>
/// Содержит имена потоков Kafka
/// </summary>
public static class KafkaStreams
{
    /// <summary>
    /// Имя потока Kafka для событий бронирования
    /// </summary>
    public const string Bookings = "Bookings";
}