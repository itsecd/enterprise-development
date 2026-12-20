using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using FitnessGym.Contracts.Grpc;

namespace FitnessGym.Tests.Integration;

/// <summary>
/// Интеграционные тесты приложения, запущенного через Aspire
/// </summary>
/// <param name="fixture">Фикстура распределённого приложения</param>
public class FitnessGymIntegrationTests(AppHostFixture fixture) : IClassFixture<AppHostFixture>
{
    /// <summary>
    /// Проверяет доступность проверки работоспособности API
    /// </summary>
    [Fact]
    public async Task HealthEndpoint_ReturnsOk()
    {
        using var client = fixture.CreateApiClient();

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

        using var client = fixture.CreateApiClient();

        using var loginResponse = await client.PostAsJsonAsync(
            "/api/auth/login",
            new { username = AppHostFixture.AdminUsername, password = AppHostFixture.AdminPassword },
            cancellationToken);

        Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);

        var body = await loginResponse.Content.ReadFromJsonAsync<JsonElement>(cancellationToken);
        var token = body.GetProperty("token").GetString();

        Assert.False(string.IsNullOrWhiteSpace(token));

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        using var authorizedResponse = await client.GetAsync("/api/clients", cancellationToken);
        Assert.Equal(HttpStatusCode.OK, authorizedResponse.StatusCode);

        using var anonymousClient = fixture.CreateApiClient();
        using var anonymousResponse = await anonymousClient.GetAsync("/api/clients", cancellationToken);

        Assert.Equal(HttpStatusCode.Unauthorized, anonymousResponse.StatusCode);
    }

    /// <summary>
    /// Проверяет отказ в доступе при неверном пароле
    /// </summary>
    [Fact]
    public async Task Login_WithWrongPassword_ReturnsUnauthorized()
    {
        using var client = fixture.CreateApiClient();

        using var response = await client.PostAsJsonAsync(
            "/api/auth/login",
            new { username = AppHostFixture.AdminUsername, password = "incorrect" },
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    /// <summary>
    /// Проверяет доступность справочников и аналитических запросов
    /// </summary>
    [Fact]
    public async Task AnalyticalEndpoints_ReturnData()
    {
        var cancellationToken = TestContext.Current.CancellationToken;

        using var client = await CreateAuthorizedClientAsync(cancellationToken);

        using var trainersResponse = await client.GetAsync("/api/trainers", cancellationToken);
        Assert.Equal(HttpStatusCode.OK, trainersResponse.StatusCode);

        var trainers = await trainersResponse.Content.ReadFromJsonAsync<JsonElement[]>(cancellationToken);
        Assert.NotEmpty(trainers!);

        using var experiencedResponse = await client.GetAsync(
            "/api/analytics/experienced-trainers",
            cancellationToken);
        Assert.Equal(HttpStatusCode.OK, experiencedResponse.StatusCode);

        var experienced = await experiencedResponse.Content
            .ReadFromJsonAsync<JsonElement[]>(cancellationToken);

        Assert.NotEmpty(experienced!);
        Assert.All(experienced!, trainer => Assert.True(trainer.GetProperty("experienceYears").GetInt32() >= 5));

        using var topResponse = await client.GetAsync("/api/analytics/top-5-trainers", cancellationToken);
        Assert.Equal(HttpStatusCode.OK, topResponse.StatusCode);

        var top = await topResponse.Content.ReadFromJsonAsync<JsonElement[]>(cancellationToken);

        Assert.Equal(5, top!.Length);

        var counts = top.Select(item => item.GetProperty("sessionsCount").GetInt32()).ToList();

        Assert.Equal(counts.OrderByDescending(count => count), counts);
    }

    /// <summary>
    /// Проверяет полный цикл создания, чтения и удаления клиента
    /// </summary>
    [Fact]
    public async Task Clients_FullCrudCycle_Succeeds()
    {
        var cancellationToken = TestContext.Current.CancellationToken;

        using var client = await CreateAuthorizedClientAsync(cancellationToken);

        var passportNumber = CreateUniquePassport("IT");

        var request = new
        {
            passportNumber,
            fullName = "Интеграционный Тест Тестович",
            gender = "Male",
            birthDate = "1990-01-01",
            phone = "+7 (900) 000-00-99",
            subscriptionStart = "2026-01-01",
            subscriptionEnd = "2027-01-01"
        };

        using var createResponse = await client.PostAsJsonAsync("/api/clients", request, cancellationToken);
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        var created = await createResponse.Content.ReadFromJsonAsync<JsonElement>(cancellationToken);
        var createdId = created.GetProperty("id").GetInt32();

        Assert.True(createdId > 0);

        using var getResponse = await client.GetAsync($"/api/clients/{createdId}", cancellationToken);
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        var fetched = await getResponse.Content.ReadFromJsonAsync<JsonElement>(cancellationToken);
        Assert.Equal(passportNumber, fetched.GetProperty("passportNumber").GetString());

        using var deleteResponse = await client.DeleteAsync($"/api/clients/{createdId}", cancellationToken);
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        using var goneResponse = await client.GetAsync($"/api/clients/{createdId}", cancellationToken);
        Assert.Equal(HttpStatusCode.NotFound, goneResponse.StatusCode);
    }

    /// <summary>
    /// Проверяет отказ при создании клиента с недопустимым полом
    /// </summary>
    [Fact]
    public async Task CreateClient_WithInvalidGender_ReturnsBadRequest()
    {
        var cancellationToken = TestContext.Current.CancellationToken;

        using var client = await CreateAuthorizedClientAsync(cancellationToken);

        var request = new
        {
            passportNumber = CreateUniquePassport("BD"),
            fullName = "Некорректный Пол",
            gender = "Unknown",
            birthDate = "1990-01-01",
            phone = "+7 (900) 000-00-98",
            subscriptionStart = "2026-01-01",
            subscriptionEnd = "2027-01-01"
        };

        using var response = await client.PostAsJsonAsync("/api/clients", request, cancellationToken);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    /// <summary>
    /// Проверяет отказ при создании клиента без обязательного поля
    /// </summary>
    [Fact]
    public async Task CreateClient_WithoutFullName_ReturnsBadRequest()
    {
        var cancellationToken = TestContext.Current.CancellationToken;

        using var client = await CreateAuthorizedClientAsync(cancellationToken);

        var request = new
        {
            passportNumber = CreateUniquePassport("EM"),
            gender = "Male",
            birthDate = "1990-01-01",
            phone = "+7 (900) 000-00-97",
            subscriptionStart = "2026-01-01",
            subscriptionEnd = "2027-01-01"
        };

        using var response = await client.PostAsJsonAsync("/api/clients", request, cancellationToken);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    /// <summary>
    /// Проверяет конфликт при повторном использовании номера паспорта
    /// </summary>
    [Fact]
    public async Task CreateClient_WithDuplicatePassport_ReturnsConflict()
    {
        var cancellationToken = TestContext.Current.CancellationToken;

        using var client = await CreateAuthorizedClientAsync(cancellationToken);

        var request = new
        {
            passportNumber = CreateUniquePassport("DP"),
            fullName = "Дубликат Паспорта",
            gender = "Female",
            birthDate = "1992-02-02",
            phone = "+7 (900) 000-00-96",
            subscriptionStart = "2026-01-01",
            subscriptionEnd = "2027-01-01"
        };

        using var firstResponse = await client.PostAsJsonAsync("/api/clients", request, cancellationToken);
        Assert.Equal(HttpStatusCode.Created, firstResponse.StatusCode);

        var created = await firstResponse.Content.ReadFromJsonAsync<JsonElement>(cancellationToken);
        var createdId = created.GetProperty("id").GetInt32();

        using var duplicateResponse = await client.PostAsJsonAsync("/api/clients", request, cancellationToken);
        Assert.Equal(HttpStatusCode.Conflict, duplicateResponse.StatusCode);

        using var cleanupResponse = await client.DeleteAsync($"/api/clients/{createdId}", cancellationToken);
        Assert.Equal(HttpStatusCode.NoContent, cleanupResponse.StatusCode);
    }

    /// <summary>
    /// Проверяет, что удаление специализации с тренерами отклоняется
    /// </summary>
    [Fact]
    public async Task DeleteSpecialization_WithTrainers_ReturnsConflict()
    {
        var cancellationToken = TestContext.Current.CancellationToken;

        using var client = await CreateAuthorizedClientAsync(cancellationToken);

        using var response = await client.DeleteAsync("/api/specializations/1", cancellationToken);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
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
        var client = fixture.CreateGrpcClient();

        var references = await client.GetReferencesAsync(
            new GetReferencesRequest(),
            cancellationToken: cancellationToken);

        Assert.NotEmpty(references.ClientIds);
        Assert.NotEmpty(references.TrainerIds);
        Assert.NotEmpty(references.Halls);

        var sessionsBefore = await fixture.GetSessionCountAsync(cancellationToken);

        using var call = client.ImportSessions(cancellationToken: cancellationToken);

        for (var batchNumber = 0; batchNumber < batchCount; batchNumber++)
        {
            var batch = new SessionBatch();

            for (var index = 0; index < batchSize; index++)
            {
                batch.Sessions.Add(AppHostFixture.CreateContract(references, batchNumber * batchSize + index));
            }

            await call.RequestStream.WriteAsync(batch, cancellationToken);
        }

        await call.RequestStream.CompleteAsync();

        var result = await call.ResponseAsync;

        Assert.Equal(batchCount * batchSize, result.ImportedCount);
        Assert.Equal(0, result.RejectedCount);

        var sessionsAfter = await fixture.GetSessionCountAsync(cancellationToken);

        Assert.Equal(sessionsBefore + batchCount * batchSize, sessionsAfter);
    }

    /// <summary>
    /// Проверяет отклонение записей с несуществующими ссылками
    /// </summary>
    [Fact]
    public async Task ImportSessions_WithInvalidData_RejectsSessions()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var client = fixture.CreateGrpcClient();

        var references = await client.GetReferencesAsync(
            new GetReferencesRequest(),
            cancellationToken: cancellationToken);

        var unknownClient = AppHostFixture.CreateContract(references, 0);
        unknownClient.ClientId = int.MaxValue;

        var unknownHall = AppHostFixture.CreateContract(references, 1);
        unknownHall.Hall = "НеизвестныйЗал";

        var invalidPeriod = AppHostFixture.CreateContract(references, 2);
        invalidPeriod.EndsTraining = invalidPeriod.StartsTraining;

        var batch = new SessionBatch();
        batch.Sessions.Add(unknownClient);
        batch.Sessions.Add(unknownHall);
        batch.Sessions.Add(invalidPeriod);

        var sessionsBefore = await fixture.GetSessionCountAsync(cancellationToken);

        using var call = client.ImportSessions(cancellationToken: cancellationToken);
        await call.RequestStream.WriteAsync(batch, cancellationToken);
        await call.RequestStream.CompleteAsync();

        var result = await call.ResponseAsync;

        Assert.Equal(0, result.ImportedCount);
        Assert.Equal(3, result.RejectedCount);

        var sessionsAfter = await fixture.GetSessionCountAsync(cancellationToken);

        Assert.Equal(sessionsBefore, sessionsAfter);
    }

    /// <summary>
    /// Проверяет, что пустой пакет ничего не сохраняет и не отклоняет
    /// </summary>
    [Fact]
    public async Task ImportSessions_WithEmptyBatch_ReturnsZeroCounters()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var client = fixture.CreateGrpcClient();

        var sessionsBefore = await fixture.GetSessionCountAsync(cancellationToken);

        using var call = client.ImportSessions(cancellationToken: cancellationToken);
        await call.RequestStream.WriteAsync(new SessionBatch(), cancellationToken);
        await call.RequestStream.CompleteAsync();

        var result = await call.ResponseAsync;

        Assert.Equal(0, result.ImportedCount);
        Assert.Equal(0, result.RejectedCount);

        var sessionsAfter = await fixture.GetSessionCountAsync(cancellationToken);

        Assert.Equal(sessionsBefore, sessionsAfter);
    }

    private async Task<HttpClient> CreateAuthorizedClientAsync(CancellationToken cancellationToken)
    {
        var client = fixture.CreateApiClient();

        using var loginResponse = await client.PostAsJsonAsync(
            "/api/auth/login",
            new { username = AppHostFixture.AdminUsername, password = AppHostFixture.AdminPassword },
            cancellationToken);

        loginResponse.EnsureSuccessStatusCode();

        var body = await loginResponse.Content.ReadFromJsonAsync<JsonElement>(cancellationToken);
        var token = body.GetProperty("token").GetString();

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        return client;
    }

    private static string CreateUniquePassport(string prefix) =>
        $"{prefix}{Guid.NewGuid():N}"[..20];
}
