using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;

namespace FitnessGym.Tests.Generation;

/// <summary>
/// Локальный TCP-прокси для проверки недоступного брокера и обрыва уже открытых соединений.
/// </summary>
internal sealed class RabbitMqProxy : IAsyncDisposable
{
    private readonly string _host;
    private readonly int _port;
    private readonly TcpListener _listener = new(IPAddress.Loopback, 0);
    private readonly ConcurrentBag<Task> _connections = [];
    private CancellationTokenSource? _stopping;
    private Task? _accepting;

    public RabbitMqProxy(Uri broker)
    {
        _host = broker.Host;
        _port = broker.Port;
        _listener.Start();
        var localPort = ((IPEndPoint)_listener.LocalEndpoint).Port;
        _listener.Stop();
        _listener = new TcpListener(IPAddress.Loopback, localPort);
        ConnectionString = new UriBuilder(broker) { Host = "127.0.0.1", Port = localPort }.Uri.ToString();
    }

    public string ConnectionString { get; }

    public void Start()
    {
        _stopping = new CancellationTokenSource();
        _listener.Start();
        _accepting = AcceptAsync(_stopping.Token);
    }

    public async Task StopAsync()
    {
        if (_stopping is null)
        {
            return;
        }
        await _stopping.CancelAsync();
        _listener.Stop();
        await _accepting!;
        await Task.WhenAll(_connections);
        _stopping.Dispose();
        _stopping = null;
    }

    private async Task AcceptAsync(CancellationToken token)
    {
        try
        {
            while (!token.IsCancellationRequested)
            {
                var client = await _listener.AcceptTcpClientAsync(token);
                _connections.Add(ForwardAsync(client, token));
            }
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested) { }
        catch (SocketException) when (token.IsCancellationRequested) { }
    }

    private async Task ForwardAsync(TcpClient client, CancellationToken token)
    {
        using (client)
        using (var upstream = new TcpClient())
        {
            try
            {
                await upstream.ConnectAsync(_host, _port, token);
                using var closed = CancellationTokenSource.CreateLinkedTokenSource(token);
                var outbound = client.GetStream().CopyToAsync(upstream.GetStream(), closed.Token);
                var inbound = upstream.GetStream().CopyToAsync(client.GetStream(), closed.Token);
                await Task.WhenAny(outbound, inbound);
                await closed.CancelAsync();
                await Task.WhenAll(outbound, inbound);
            }
            catch (Exception exception) when (exception is OperationCanceledException or IOException or SocketException) { }
        }
    }

    public async ValueTask DisposeAsync() => await StopAsync();
}
