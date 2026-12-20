using Confluent.Kafka;

namespace FitnessClub.Infrastructure.Kafka;

public static class KafkaErrorClassifier
{
    public static bool IsTransient(Error error) =>
        !error.IsFatal && (error.Code is
            ErrorCode.NetworkException or ErrorCode.BrokerNotAvailable or ErrorCode.Local_UnknownPartition or
            ErrorCode.NotEnoughReplicas or ErrorCode.NotEnoughReplicasAfterAppend or
            ErrorCode.GroupCoordinatorNotAvailable or ErrorCode.NotCoordinatorForGroup or
            ErrorCode.Local_Transport or ErrorCode.Local_AllBrokersDown or ErrorCode.Local_QueueFull or
            ErrorCode.Local_TimedOut or ErrorCode.Local_MsgTimedOut or ErrorCode.RequestTimedOut or
            ErrorCode.Local_UnknownTopic or ErrorCode.UnknownTopicOrPart or ErrorCode.UnknownTopicId or
            ErrorCode.LeaderNotAvailable or ErrorCode.NotLeaderForPartition or ErrorCode.NotController);
}
