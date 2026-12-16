using BeautySalon.Contracts.Grpc;
using Bogus;
using Grpc.Core;
using Grpc.Net.Client;
using Google.Protobuf.WellKnownTypes;

namespace BeautySalon.DataGenerator;

/// <summary>
/// Фоновый сервис, генерирующий записи через Bogus и отправляющий их на сервер по gRPC.
/// </summary>
public class DataGeneratorWorker(
    IConfiguration configuration,
    ILogger<DataGeneratorWorker> logger) : BackgroundService
{
    private const int AppointmentsCount = 50;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // Адрес gRPC-сервера берём из конфигурации/переменных окружения
        var serverUrl = configuration["GrpcServerUrl"]
            ?? configuration["services:beauty-salon-server:https:0"]
            ?? configuration["services:beauty-salon-server:http:0"]
            ?? "https://localhost:7129";

        logger.LogInformation("DataGenerator запущен. Целевой сервер: {ServerUrl}", serverUrl);

        // Генерируем данные через Bogus
        var faker = new Faker<AppointmentMessage>("ru")
            .RuleFor(a => a.StartTime, f => Timestamp.FromDateTime(
                DateTime.SpecifyKind(f.Date.Between(DateTime.UtcNow.AddDays(-30), DateTime.UtcNow.AddDays(30)), DateTimeKind.Utc)))
            .RuleFor(a => a.IsRegularClient, f => f.Random.Bool(0.3f))
            .RuleFor(a => a.ClientId, f => f.Random.Int(1, 15))
            .RuleFor(a => a.MasterId, f => f.Random.Int(101, 112))
            .RuleFor(a => a.ServiceId, f => f.Random.Int(201, 210));

        var appointments = faker.Generate(AppointmentsCount);

        // Повторные попытки подключения к серверу
        const int maxRetries = 10;
        for (var attempt = 1; attempt <= maxRetries; attempt++)
        {
            try
            {
                using var channel = GrpcChannel.ForAddress(serverUrl);
                var client = new AppointmentGrpc.AppointmentGrpcClient(channel);

                logger.LogInformation("Попытка {Attempt}/{MaxRetries}: отправка {Count} записей по gRPC...",
                    attempt, maxRetries, appointments.Count);

                using var call = client.SendAppointments();

                foreach (var appointment in appointments)
                {
                    await call.RequestStream.WriteAsync(appointment, stoppingToken);
                }

                await call.RequestStream.CompleteAsync();
                var reply = await call.ResponseAsync;

                logger.LogInformation("gRPC-поток завершён. Сервер сохранил {ReceivedCount} записей.",
                    reply.ReceivedCount);
                return;
            }
            catch (Exception ex) when (attempt < maxRetries && !stoppingToken.IsCancellationRequested)
            {
                logger.LogWarning(ex, "Не удалось отправить данные (попытка {Attempt}/{MaxRetries}). Повтор через 3 секунды...",
                    attempt, maxRetries);
                await Task.Delay(TimeSpan.FromSeconds(3), stoppingToken);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Ошибка при отправке данных по gRPC после {MaxRetries} попыток.", maxRetries);
                throw;
            }
        }
    }
}