using FitnessClub.Api.Messaging;
using FitnessClub.Contracts.Dto;
using Grpc.Core;

namespace FitnessClub.Contracts.Grpc;

/// <summary>
/// Серверная реализация gRPC-сервиса <see cref="BookingIngestion"/>:
/// принимает поток контрактов записей и публикует каждый контракт в Kafka
/// через <see cref="KafkaBookingProducer"/> для последующего сохранения в БД.
/// </summary>
public sealed class BookingIngestionService(KafkaBookingProducer producer, ILogger<BookingIngestionService> logger)
    : BookingIngestion.BookingIngestionBase
{
    /// <inheritdoc/>
    public override async Task<ImportSummary> ImportBookings(
        IAsyncStreamReader<BookingMessage> requestStream, ServerCallContext context)
    {
        var accepted = 0;
        while (await requestStream.MoveNext(context.CancellationToken))
        {
            var item = requestStream.Current;
            if (!Guid.TryParse(item.Id, out var id) ||
                !Guid.TryParse(item.ClientId, out var clientId) ||
                !Guid.TryParse(item.TrainerId, out var trainerId) ||
                !DateTime.TryParse(item.ScheduledAt, null, System.Globalization.DateTimeStyles.RoundtripKind, out var scheduledAt) ||
                string.IsNullOrWhiteSpace(item.HallName))
                throw new RpcException(new Status(StatusCode.InvalidArgument, "Некорректный контракт записи на занятие."));

            var dto = new BookingImportDto(id, clientId, trainerId, item.HallName, scheduledAt, item.IsTrial);
            await producer.PublishAsync(dto, context.CancellationToken);
            accepted++;
        }

        logger.LogInformation("Получен поток из {Count} контрактов записи.", accepted);
        return new ImportSummary { Accepted = accepted, Message = "Контракты переданы в Kafka." };
    }
}
