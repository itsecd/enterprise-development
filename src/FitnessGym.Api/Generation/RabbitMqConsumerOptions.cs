using System.ComponentModel.DataAnnotations;
using FitnessGym.Contracts.Generation;

namespace FitnessGym.Api.Generation;

public sealed class RabbitMqConsumerOptions
{
    [Required]
    public string QueueName { get; init; } = GenerationProtocol.DefaultQueueName;

    [Range(1, 30)]
    public int RetryDelaySeconds { get; init; } = 2;
}
