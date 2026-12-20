using FitnessClub.Contracts.Interfaces;
using FitnessClub.Contracts.Messaging;

namespace FitnessClub.Infrastructure.Kafka;

internal sealed class DisabledEventPublisher<TDto> : IEntityEventPublisher<TDto>
{
    public Task PublishAsync(EntityChangedEvent<TDto> entityChangedEvent,
        CancellationToken cancellationToken = default) => Task.CompletedTask;
}
