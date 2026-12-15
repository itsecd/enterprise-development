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
    /// <summary>
    /// Топик повторных попыток обработки событий бронирований
    /// </summary>
    public const string BookingsRetry = "fitnessclub.bookings.retry.v1";
    /// <summary>
    /// Топик сообщений в очередь(типа) dead letter
    /// </summary>
    public const string BookingsDeadLetter = "fitnessclub.bookings.deadletter.v1";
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
