using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Aspire.Hosting.Testing;
using FitnessGym.Contracts.Grpc;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using Grpc.Net.Client;
using MySqlConnector;

namespace FitnessGym.Tests.Integration;

/// <summary>
/// Интеграционные тесты приложения, запущенного через Aspire
/// </summary>
/// <param name="fixture">Фикстура распределённого приложения</param>
public class FitnessGymIntegrationTests(AppHostFixture fixture) : IClassFixture<AppHostFixture>
{
    private const string ApiResource = "fitnessgym-api";
    private const string DatabaseResource = "fitnessgymdb";

    /// <summary>
    /// Проверяет доступность проверки работоспособности API
    /// </summary>
    [Fact]
    public async Task HealthEndpoint_ReturnsOk()
    {
        using var client = CreateApiClient();

        using var response = await client.GetAsync(
            "/health",
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    /// <summary>
    /// Проверяет вход администратора и доступ к защищённому эндпоинту
    /// </summary>
    [Fact]
    public async Task Login_WithSeededAdmin_ReturnsToken()
    {
        var cancellationToken = TestContext.Current.CancellationToken;

        using var client = CreateApiClient();

        using var loginResponse = await client.PostAsJsonAsync(
            "/api/auth/login",
            new { username = "admin", password = "password" },
            cancellationToken);

        Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);

        var body = await loginResponse.Content.ReadFromJsonAsync<JsonElement>(cancellationToken);
        var token = body.GetProperty("token").GetString();

        Assert.False(string.IsNullOrWhiteSpace(token));

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        using var authorizedResponse = await client.GetAsync("/api/clients", cancellationToken);
        Assert.Equal(HttpStatusCode.OK, authorizedResponse.StatusCode);

        using var anonymousClient = CreateApiClient();
        using var anonymousResponse = await anonymousClient.GetAsync("/api/clients", cancellationToken);

        Assert.Equal(HttpStatusCode.Unauthorized, anonymousResponse.StatusCode);
    }

    /// <summary>
    /// Проверяет потоковый импорт записей и их сохранение в базе данных
    /// </summary>
    [Fact]
    public async Task ImportSessions_PersistsAllSessions()
    {
        const int batchCount = 3;
        const int batchSize = 4;

        var cancellationToken = TestContext.Current.CancellationToken;
        var client = CreateGrpcClient();

        var references = await client.GetReferencesAsync(
            new GetReferencesRequest(),
            cancellationToken: cancellationToken);

        Assert.NotEmpty(references.ClientIds);
        Assert.NotEmpty(references.TrainerIds);
        Assert.NotEmpty(references.Halls);

        var sessionsBefore = await CountSessionsAsync(cancellationToken);

        using var call = client.ImportSessions(cancellationToken: cancellationToken);

        for (var batchNumber = 0; batchNumber < batchCount; batchNumber++)
        {
            var batch = new SessionBatch();

            for (var index = 0; index < batchSize; index++)
            {
                batch.Sessions.Add(CreateContract(references, batchNumber * batchSize + index));
            }

            await call.RequestStream.WriteAsync(batch, cancellationToken);
        }

        await call.RequestStream.CompleteAsync();

        var result = await call.ResponseAsync;

        Assert.Equal(batchCount * batchSize, result.ImportedCount);
        Assert.Equal(0, result.RejectedCount);

        var sessionsAfter = await CountSessionsAsync(cancellationToken);

        Assert.Equal(sessionsBefore + batchCount * batchSize, sessionsAfter);
    }

    /// <summary>
    /// Проверяет отклонение записей с несуществующими ссылками
    /// </summary>
    [Fact]
    public async Task ImportSessions_WithInvalidData_RejectsSessions()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var client = CreateGrpcClient();

        var references = await client.GetReferencesAsync(
            new GetReferencesRequest(),
            cancellationToken: cancellationToken);

        var unknownClient = CreateContract(references, 0);
        unknownClient.ClientId = int.MaxValue;

        var unknownHall = CreateContract(references, 1);
        unknownHall.Hall = "НеизвестныйЗал";

        var invalidPeriod = CreateContract(references, 2);
        invalidPeriod.EndsTraining = invalidPeriod.StartsTraining;

        var batch = new SessionBatch();
        batch.Sessions.Add(unknownClient);
        batch.Sessions.Add(unknownHall);
        batch.Sessions.Add(invalidPeriod);

        var sessionsBefore = await CountSessionsAsync(cancellationToken);

        using var call = client.ImportSessions(cancellationToken: cancellationToken);
        await call.RequestStream.WriteAsync(batch, cancellationToken);
        await call.RequestStream.CompleteAsync();

        var result = await call.ResponseAsync;

        Assert.Equal(0, result.ImportedCount);
        Assert.Equal(3, result.RejectedCount);

        var sessionsAfter = await CountSessionsAsync(cancellationToken);

        Assert.Equal(sessionsBefore, sessionsAfter);
    }

    private HttpClient CreateApiClient()
    {
        var endpoint = fixture.App.GetEndpoint(ApiResource, "https");

        return new HttpClient(new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback =
                HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
        })
        {
            BaseAddress = endpoint
        };
    }

    private SessionImportGrpc.SessionImportGrpcClient CreateGrpcClient()
    {
        var httpClient = CreateApiClient();
        var channel = GrpcChannel.ForAddress(
            httpClient.BaseAddress!,
            new GrpcChannelOptions { HttpClient = httpClient });

        return new SessionImportGrpc.SessionImportGrpcClient(channel);
    }

    private static SessionContract CreateContract(GetReferencesResponse references, int index)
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

    private async Task<long> CountSessionsAsync(CancellationToken cancellationToken)
    {
        var connectionString = await fixture.App.GetConnectionStringAsync(
            DatabaseResource,
            cancellationToken);

        await using var connection = new MySqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);

        await using var command = new MySqlCommand("SELECT COUNT(*) FROM training_sessions", connection);

        return Convert.ToInt64(await command.ExecuteScalarAsync(cancellationToken));
    }
}
