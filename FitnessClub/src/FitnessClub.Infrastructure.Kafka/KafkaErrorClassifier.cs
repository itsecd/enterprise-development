using Confluent.Kafka;
using Confluent.Kafka.Admin;

namespace FitnessClub.Infrastructure.Kafka;

public static class KafkaErrorClassifier
{
    public static bool IsTransient(Error error) =>
        !error.IsFatal && (error.Code is
            ErrorCode.Local_Transport or ErrorCode.Local_AllBrokersDown or
            ErrorCode.Local_TimedOut or ErrorCode.Local_MsgTimedOut or ErrorCode.Local_QueueFull or
            ErrorCode.Local_UnknownTopic or ErrorCode.UnknownTopicOrPart or ErrorCode.GroupLoadInProgress or
            ErrorCode.RequestTimedOut or ErrorCode.NetworkException or ErrorCode.BrokerNotAvailable or
            ErrorCode.LeaderNotAvailable or ErrorCode.NotLeaderForPartition or ErrorCode.NotController or
            ErrorCode.NotEnoughReplicas or ErrorCode.NotEnoughReplicasAfterAppend or
            ErrorCode.GroupCoordinatorNotAvailable or ErrorCode.NotCoordinatorForGroup);

    internal static bool CanRetryCreation(KafkaException exception) =>
        exception is CreateTopicsException batch
            ? batch.Results.All(r => r.Error.Code is ErrorCode.NoError or ErrorCode.TopicAlreadyExists
                || IsTransient(r.Error)) : IsTransient(exception.Error);
}
