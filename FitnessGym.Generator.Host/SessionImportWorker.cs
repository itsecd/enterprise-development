using FitnessGym.Contracts.Grpc;
using FitnessGym.Contracts.Import;
using Grpc.Core;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace FitnessGym.Generator.Host;

/// <summary>
/// Генерирует записи на занятия и передаёт их на сервер потоком
/// </summary>
public sealed class SessionImportWorker(
    TrainingSessionGenerator generator,
    SessionImportGrpc.SessionImportGrpcClient client,
    IOptions<GeneratorOptions> options,
    IHostApplicationLifetime lifetime,
    ILogger<SessionImportWorker> logger) : BackgroundService
{
    /// <summary>
    /// Запускает генерацию и отправку записей на сервер
    /// </summary>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            await SendAsync(stoppingToken);
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
            logger.LogInformation("Отправка записей отменена");
        }
        catch (RpcException exception)
        {
            logger.LogError(
                "Сервер отклонил запрос: {StatusCode} {Detail}",
                exception.StatusCode,
                exception.Status.Detail);

            Environment.ExitCode = 1;
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Ошибка генерации и отправки записей");
            Environment.ExitCode = 1;
        }
        finally
        {
            lifetime.StopApplication();
        }
    }

    private async Task SendAsync(CancellationToken stoppingToken)
    {
        var settings = options.Value;

        var references = await LoadReferencesAsync(settings, stoppingToken);

        logger.LogInformation(
            "Получены справочники: {ClientCount} клиентов, {TrainerCount} тренеров, {HallCount} залов",
            references.ClientIds.Count,
            references.TrainerIds.Count,
            references.Halls.Count);

        using var call = client.ImportSessions(cancellationToken: stoppingToken);

        for (var number = 1; number <= settings.BatchCount; number++)
        {
            var sessions = generator.Generate(references, settings.BatchSize);

            var batch = new SessionBatch();
            batch.Sessions.AddRange(sessions.Select(SessionContractMapper.ToContract));

            await call.RequestStream.WriteAsync(batch, stoppingToken);

            logger.LogInformation(
                "Отправлен пакет {Number} из {Total} ({Size} записей)",
                number,
                settings.BatchCount,
                sessions.Count);

            if (number < settings.BatchCount)
            {
                await Task.Delay(settings.DelayMilliseconds, stoppingToken);
            }
        }

        await call.RequestStream.CompleteAsync();

        var result = await call.ResponseAsync.WaitAsync(stoppingToken);

        logger.LogInformation(
            "Импорт завершён: сохранено {Imported}, отклонено {Rejected}",
            result.ImportedCount,
            result.RejectedCount);

        if (result.RejectedCount > 0)
        {
            logger.LogWarning("Часть записей отклонена сервером");
        }
    }

    private async Task<TrainingReferences> LoadReferencesAsync(
        GeneratorOptions settings,
        CancellationToken stoppingToken)
    {
        for (var attempt = 1; attempt <= settings.RetryAttempts; attempt++)
        {
            try
            {
                var response = await client.GetReferencesAsync(
                    new GetReferencesRequest(),
                    cancellationToken: stoppingToken);

                return new TrainingReferences(
                    response.ClientIds,
                    response.TrainerIds,
                    response.Halls);
            }
            catch (RpcException exception) when (attempt < settings.RetryAttempts)
            {
                logger.LogWarning(
                    "Сервер недоступен, попытка {Attempt} из {Total}: {StatusCode}",
                    attempt,
                    settings.RetryAttempts,
                    exception.StatusCode);

                await Task.Delay(settings.RetryDelayMilliseconds, stoppingToken);
            }
        }

        throw new InvalidOperationException("Не удалось получить справочные данные с сервера");
    }
}
