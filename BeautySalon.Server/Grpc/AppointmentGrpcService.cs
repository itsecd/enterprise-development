using BeautySalon.Contracts.Grpc;
using BeautySalon.Contracts.Messaging;
using BeautySalon.Domain.Entities;
using BeautySalon.Domain.Repositories;
using BeautySalon.Server.RabbitMq;
using Grpc.Core;

namespace BeautySalon.Server.Grpc;





/// <summary>
/// gRPC-сервис для приёма потока записей от генератора данных.
/// </summary>
/// <param name="appointmentRepository">Репозиторий записи.</param>
/// <param name="clientRepository">Репозиторий клиента.</param>
/// <param name="masterRepository">Репозиторий мастераю.</param>
/// <param name="serviceRepository">Репозиторий услуги.</param>
/// <param name="logger">Логгер.</param>
/// <param name="rabbitMqPublisher">Публикатор сообщений.</param>
public class AppointmentGrpcService(
    IAppointmentRepository appointmentRepository,
    IClientRepository clientRepository,
    IMasterRepository masterRepository,
    IServiceRepository serviceRepository,
    IRabbitMqPublisher rabbitMqPublisher,
    ILogger<AppointmentGrpcService> logger) : AppointmentGrpc.AppointmentGrpcBase
{
    /// <summary>
    /// Принимает поток записей от клиента и сохраняет их в базу данных.
    /// </summary>
    /// <param name="requestStream">Асинхронный поток входящих сообщений от клиента.</param>
    /// <param name="context">Контекст gRPC-вызова на сервере.</param>
    public override async Task<SendAppointmentsReply> SendAppointments(
        IAsyncStreamReader<AppointmentMessage> requestStream,
        ServerCallContext context)
    {
        var receivedCount = 0;

        try
        {
            await foreach (var message in requestStream.ReadAllAsync(context.CancellationToken))
            {
                var client = await clientRepository.GetByIdAsync(message.ClientId);
                var master = await masterRepository.GetByIdAsync(message.MasterId);
                var service = await serviceRepository.GetByIdAsync(message.ServiceId);

                if (client is null || master is null || service is null)
                {
                    logger.LogWarning("Пропущена запись: неверные ID (Client={ClientId}, Master={MasterId}, Service={ServiceId}).",
                        message.ClientId, message.MasterId, message.ServiceId);
                    continue;
                }

                var appointment = new Appointment
                {
                    StartTime = message.StartTime.ToDateTime(),
                    IsRegularClient = message.IsRegularClient,
                    ClientId = client.Id,
                    Client = client,
                    MasterId = master.Id,
                    Master = master,
                    ServiceId = service.Id,
                    Service = service
                };

                await appointmentRepository.AddAsync(appointment);

                // Публикуем событие в RabbitMQ
                await rabbitMqPublisher.PublishAsync(new AppointmentCreatedEvent
                {
                    AppointmentId = appointment.Id,
                    StartTime = appointment.StartTime,
                    IsRegularClient = appointment.IsRegularClient,
                    ClientId = appointment.ClientId,
                    MasterId = appointment.MasterId,
                    ServiceId = appointment.ServiceId
                }, context.CancellationToken);

                receivedCount++;
            }

            logger.LogInformation("gRPC: успешно получено и сохранено {Count} записей.", receivedCount);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Ошибка при обработке потока записей через gRPC.");
            throw new RpcException(new Status(StatusCode.Internal, "Ошибка сохранения записей."));
        }

        return new SendAppointmentsReply { ReceivedCount = receivedCount };
    }
}