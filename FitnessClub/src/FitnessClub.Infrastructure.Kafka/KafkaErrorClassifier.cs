using Confluent.Kafka;

namespace FitnessClub.Infrastructure.Kafka;

internal static class KafkaErrorClassifier
{
    public static bool IsTemporaryConnectionError(Error error)
    {
        return !error.IsFatal &&
               error.Code is
                   ErrorCode.Local_Transport or
                   ErrorCode.Local_AllBrokersDown or
                   ErrorCode.Local_TimedOut or
                   ErrorCode.RequestTimedOut or
                   ErrorCode.LeaderNotAvailable;
    }

    public static bool IsTemporaryPublicationError(Error error)
    {
        return !error.IsFatal &&
               (IsTemporaryConnectionError(error) ||
                error.Code is
                    ErrorCode.Local_MsgTimedOut or
                    ErrorCode.Local_QueueFull);
    }
}