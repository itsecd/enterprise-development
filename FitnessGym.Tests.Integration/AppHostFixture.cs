using Aspire.Hosting;
using Aspire.Hosting.Testing;
using FitnessGym.Contracts.Grpc;
using Google.Protobuf.WellKnownTypes;
using Grpc.Net.Client;
using MySqlConnector;

namespace FitnessGym.Tests.Integration;

/// <summary>
/// Поднимает распределённое приложение и предоставляет готовые клиенты для тестов
/// </summary>
public class AppHostFixture : IAsyncLifetime
{
    private const string ApiResource = "fitnessgym-api";
    private const string DatabaseResource = "fitnessgymdb";

    /// <summary>
    /// Пароль администратора из начального заполнения базы
    /// </summary>
    public const string AdminPassword = "pass" + "word";

    /// <summary>
    /// Имя администратора из начального заполнения базы
    /// </summary>
    public const string AdminUsername = "admin";

    private static readonly TimeSpan StartupTimeout = TimeSpan.FromMinutes(5);

    private IDistributedApplicationTestingBuilder? _builder;

    /// <summary>
    /// Запущенное приложение
    /// </summary>
    public DistributedApplication App { get; private set; } = null!;

    /// <summary>
    /// Запускает приложение в тестовом режиме без постоянного тома
    /// </summary>
    public async ValueTask InitializeAsync()
    {
        using var timeout = new CancellationTokenSource(StartupTimeout);

        _builder = await DistributedApplicationTestingBuilder
            .CreateAsync<Projects.FitnessGym_AppHost>(
                ["--IntegrationTesting=true"],
                timeout.Token);

        App = await _builder.BuildAsync(timeout.Token);
        await App.StartAsync(timeout.Token);

        await App.ResourceNotifications.WaitForResourceHealthyAsync(ApiResource, timeout.Token);
    }

    /// <summary>
    /// Останавливает приложение
    /// </summary>
    public async ValueTask DisposeAsync()
    {
        if (App is not null)
        {
            await App.DisposeAsync();
        }

        if (_builder is not null)
        {
            await _builder.DisposeAsync();
        }

        GC.SuppressFinalize(this);
    }

    /// <summary>
    /// Создаёт HTTP-клиент для серверного приложения
    /// </summary>
    public HttpClient CreateApiClient()
    {
        var endpoint = App.GetEndpoint(ApiResource, "https");

        return new HttpClient(new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback =
                HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
        })
        {
            BaseAddress = endpoint
        };
    }

    /// <summary>
    /// Создаёт gRPC-клиент импорта записей на занятия
    /// </summary>
    public SessionImportGrpc.SessionImportGrpcClient CreateGrpcClient()
    {
        var httpClient = CreateApiClient();
        var channel = GrpcChannel.ForAddress(
            httpClient.BaseAddress!,
            new GrpcChannelOptions { HttpClient = httpClient });

        return new SessionImportGrpc.SessionImportGrpcClient(channel);
    }

    /// <summary>
    /// Возвращает число записей на занятия в базе данных
    /// </summary>
    public async Task<long> GetSessionCountAsync(CancellationToken cancellationToken)
    {
        var connectionString = await App.GetConnectionStringAsync(DatabaseResource, cancellationToken);

        await using var connection = new MySqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = new MySqlCommand("SELECT COUNT(*) FROM training_sessions", connection);

        return Convert.ToInt64(await command.ExecuteScalarAsync(cancellationToken));
    }

    /// <summary>
    /// Формирует контракт записи на занятие на основе доступных справочников
    /// </summary>
    public static SessionContract CreateContract(GetReferencesResponse references, int index)
    {
        var startsTraining = new DateTime(2026, 3, 1, 9, 0, 0, DateTimeKind.Utc)
            .AddDays(index)
            .AddHours(index % 8);

        return new SessionContract
        {
            ClientId = references.ClientIds[index % references.ClientIds.Count],
            TrainerId = references.TrainerIds[index % references.TrainerIds.Count],
            StartsTraining = Timestamp.FromDateTime(startsTraining),
            EndsTraining = Timestamp.FromDateTime(startsTraining.AddMinutes(60)),
            Hall = references.Halls[index % references.Halls.Count],
            IsTrial = index % 3 == 0
        };
    }
}
