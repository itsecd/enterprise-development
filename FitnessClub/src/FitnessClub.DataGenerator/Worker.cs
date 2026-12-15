using System.Text.Json;
using FitnessClub.Contracts.Dtos.Read;
using FitnessClub.Contracts.Exceptions;
using FitnessClub.Contracts.Interfaces;
using FitnessClub.DataGenerator.Clients;
using FitnessClub.DataGenerator.Generators;
using Polly;

namespace FitnessClub.DataGenerator;

public sealed class Worker(
    BookingGenerator generator,
    FitnessClubApiClient apiClient,
    IEntityEventPublisher<BookingDto> publisher,
    IConfiguration configuration,
    ILogger<Worker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        var intervalSeconds = configuration.GetValue(
            "Generator:IntervalSeconds", 5);
        if (intervalSeconds <= 0)
        {
            throw new InvalidOperationException(
                "Интервал генерации должен быть больше нуля.");
        }

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var clientIdsTask = apiClient
                    .GetIdsAsync<ClientDto>("api/clients", stoppingToken);
                var trainerIdsTask = apiClient
                    .GetIdsAsync<TrainerDto>("api/trainers", stoppingToken);
                var hallIdsTask = apiClient
                    .GetIdsAsync<HallDto>("api/halls", stoppingToken);

                await Task.WhenAll(clientIdsTask, trainerIdsTask, hallIdsTask);

                var clientIds = await clientIdsTask;
                var trainerIds = await trainerIdsTask;
                var hallIds = await hallIdsTask;
                
                if (clientIds.Length == 0 ||
                    trainerIds.Length == 0 ||
                    hallIds.Length == 0)
                {
                    logger.LogWarning(
                        "Недостаточно данных для генерации бронирования");
                }
                else
                {
                    var entityEvent = generator.Generate(
                        clientIds,
                        trainerIds,
                        hallIds);
                    try
                    {
                        await publisher.PublishAsync(entityEvent, stoppingToken);
                        if (logger.IsEnabled(LogLevel.Information))
                        {
                            logger.LogInformation(
                                "Отправлено событие {EventType} для бронирования {BookingId}",
                                entityEvent.EventType,
                                entityEvent.EntityId);
                        }
                    }
                    catch (EventPublicationException exception) when (exception.IsTransient)
                    {
                        logger.LogWarning(
                            exception,
                            "Не удалось подтвердить публикацию бронирования {BookingId}",
                            entityEvent.EntityId);
                    }
                }
            }
            catch (Exception exception) when (
                exception is HttpRequestException
                    or JsonException
                    or ExecutionRejectedException ||
                exception is OperationCanceledException &&
                !stoppingToken.IsCancellationRequested)
            {
                logger.LogWarning(exception, "Не удалось получить данные из API");
            }
            await Task.Delay(TimeSpan.FromSeconds(intervalSeconds), stoppingToken);
        }
    }
}