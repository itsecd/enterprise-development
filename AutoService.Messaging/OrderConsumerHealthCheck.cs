using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace AutoService.Messaging;

internal sealed class OrderConsumerHealthCheck(OrderConsumer consumer) : IHealthCheck
{
    public Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(consumer.IsReady
            ? HealthCheckResult.Healthy()
            : HealthCheckResult.Unhealthy("The order queue consumer is disconnected."));
    }
}
