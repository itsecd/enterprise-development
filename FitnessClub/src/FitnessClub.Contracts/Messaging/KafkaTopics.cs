namespace FitnessClub.Contracts.Messaging;

/// <summary>
/// Имена Kafka-топиков приложения | пускай пока в одном файле
/// </summary>
public static class KafkaTopics
{
    /// <summary>
    /// Топик событий бронирований
    /// </summary>
    public const string Bookings = "fitnessclub.bookings.v1";
}

/// <summary>
/// Идентификаторы групп Kafka consumer приложения
/// </summary>
public static class KafkaConsumerGroups
{
    /// <summary>
    /// Группа consumer для событий бронирований
    /// </summary>
    public const string BookingEvents = "fitnessclub-booking-events";
}
