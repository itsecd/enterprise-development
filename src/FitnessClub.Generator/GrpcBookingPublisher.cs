using FitnessClub.Contracts.Grpc;
using Grpc.Core;
using Grpc.Net.Client;
using Microsoft.Extensions.Logging;

namespace FitnessClub.Generator;

/// <summary>
/// Отправляет пакет контрактов на сервер потоковым gRPC-вызовом
/// <c>BookingIngestion.ImportBookings</c> с экспоненциальными повторами
/// при сбоях подключения и передачи.
/// </summary>
public sealed class GrpcBookingPublisher : IAsyncDisposable
{
    private readonly string _address;
    private readonly ILogger<GrpcBookingPublisher> _logger;
    private GrpcChannel? _channel;
    private BookingIngestion.BookingIngestionClient? _client;

    /// <summary>Создаёт отправщика для указанного адреса gRPC-эндпоинта API.</summary>
    public GrpcBookingPublisher(string address, ILogger<GrpcBookingPublisher> logger)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(address);
        _address = address;
        _logger = logger;
    }

    /// <summary>Отправляет поток контрактов и возвращает количество принятых сервером.</summary>
    public async Task<int> PublishAsync(IReadOnlyList<BookingMessage> batch, CancellationToken cancellationToken)
    {
        const int maxAttempts = 6;
        var retrySeconds = 1;
        for (var attempt = 1; ; attempt++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            try
            {
                _channel ??= CreateChannel(_address);
                _client ??= new BookingIngestion.BookingIngestionClient(_channel);
                using var call = _client.ImportBookings(cancellationToken: cancellationToken);
                foreach (var booking in batch)
                    await call.RequestStream.WriteAsync(booking, cancellationToken);
                await call.RequestStream.CompleteAsync();

                var response = await call.ResponseAsync;
                _logger.LogInformation(
                    "Поток из {Sent} контрактов отправлен; сервер принял {Accepted}. {Message}",
                    batch.Count, response.Accepted, response.Message);
                return response.Accepted;
            }
            catch (RpcException ex) when (attempt < maxAttempts && !cancellationToken.IsCancellationRequested)
            {
                _logger.LogWarning(
                    "Отправка потока не удалась (попытка {Attempt}/{Max}, {Status}). Повтор через {Seconds} с.",
                    attempt, maxAttempts, ex.StatusCode, retrySeconds);
                await DisposeAsync();
                await Task.Delay(TimeSpan.FromSeconds(retrySeconds), cancellationToken);
                retrySeconds = Math.Min(retrySeconds * 2, 30);
            }
        }
    }

    private static GrpcChannel CreateChannel(string address)
    {
        // Разрешаем HTTP/2 без TLS для контейнеров/localhost в Aspire.
        AppContext.SetSwitch("System.Net.Http.SocketsHttpHandler.Http2UnencryptedSupport", true);
        return GrpcChannel.ForAddress(address);
    }

    /// <inheritdoc/>
    public async ValueTask DisposeAsync()
    {
        if (_channel is not null)
        {
            await _channel.ShutdownAsync();
            _channel.Dispose();
            _channel = null;
            _client = null;
        }
    }
}
