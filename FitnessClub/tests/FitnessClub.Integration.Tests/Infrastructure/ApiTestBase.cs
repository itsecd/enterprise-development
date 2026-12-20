using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FitnessClub.Contracts.Interfaces;
using Xunit;

namespace FitnessClub.Integration.Tests.Infrastructure;

/// <summary>
/// Предоставляет HTTP-запросы и очистку созданных сущностей для интеграционных тестов
/// </summary>
/// <param name="fixture">Общая фикстура запущенного приложения</param>
public abstract class ApiTestBase(ApiFixture fixture) : IAsyncLifetime
{
    protected ApiFixture Fixture { get; } = fixture;
    private readonly List<(string Route, int Id)> _createdResources = [];

    /// <summary>
    /// Клиент для обращения к API
    /// </summary>
    protected HttpClient Client => Fixture.Client;

    /// <inheritdoc />
    public ValueTask InitializeAsync() => ValueTask.CompletedTask;

    /// <summary>
    /// Удаляет созданные тестом ресурсы в порядке, обратном их созданию
    /// </summary>
    public async ValueTask DisposeAsync()
    {
        foreach (var (route, id) in _createdResources.AsEnumerable().Reverse())
        {
            using var response = await Client.DeleteAsync(
                $"/api/{route}/{id}",
                CancellationToken.None);
            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        }
        GC.SuppressFinalize(this);
    }

    /// <summary>
    /// Получает все сущности указанного типа и проверяет успешный статус ответа
    /// </summary>
    protected async Task<IReadOnlyList<TDto>> GetAllAsync<TDto>(
        string route,
        CancellationToken cancellationToken)
    {
        using var response = await Client.GetAsync($"/api/{route}", cancellationToken);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result = await response.Content.ReadFromJsonAsync<List<TDto>>(
            TestJson.Options,
            cancellationToken);
        Assert.NotNull(result);
        return result;
    }

    /// <summary>
    /// Получает сущность по идентификатору и проверяет успешный статус ответа
    /// </summary>
    protected async Task<TDto> GetByIdAsync<TDto>(
        string route,
        int id,
        CancellationToken cancellationToken)
    {
        using var response = await Client.GetAsync($"/api/{route}/{id}", cancellationToken);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result = await response.Content.ReadFromJsonAsync<TDto>(
            TestJson.Options,
            cancellationToken);
        Assert.NotNull(result);
        return result;
    }

    /// <summary>
    /// Создаёт сущность, проверяет ответ 201 и регистрирует её для последующего удаления
    /// </summary>
    protected async Task<TDto> CreateAsync<TDto>(
        string route,
        object payload,
        CancellationToken cancellationToken)
        where TDto : class, IHasId
    {
        using var response = await PostAsync(route, payload, cancellationToken);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);

        var created = await response.Content.ReadFromJsonAsync<TDto>(
            TestJson.Options,
            cancellationToken);
        Assert.NotNull(created);
        Assert.True(created.Id > 0);
        _createdResources.Add((route, created.Id));
        return created;
    }

    /// <summary>
    /// Отправляет POST-запрос с JSON-содержимым
    /// </summary>
    protected async Task<HttpResponseMessage> PostAsync(
        string route,
        object payload,
        CancellationToken cancellationToken)
    {
        using var content = JsonContent.Create(
            payload,
            payload.GetType(),
            options: TestJson.Options);
        return await Client.PostAsync($"/api/{route}", content, cancellationToken);
    }

    /// <summary>
    /// Отправляет PUT-запрос с JSON-содержимым
    /// </summary>
    protected async Task<HttpResponseMessage> PutAsync(
        string route,
        int id,
        object payload,
        CancellationToken cancellationToken)
    {
        using var content = JsonContent.Create(
            payload,
            payload.GetType(),
            options: TestJson.Options);
        return await Client.PutAsync($"/api/{route}/{id}", content, cancellationToken);
    }

    /// <summary>
    /// Отправляет DELETE-запрос и исключает успешно удалённый ресурс из очистки
    /// </summary>
    protected async Task<HttpResponseMessage> DeleteAsync(
        string route,
        int id,
        CancellationToken cancellationToken)
    {
        var response = await Client.DeleteAsync($"/api/{route}/{id}", cancellationToken);
        if (response.StatusCode == HttpStatusCode.NoContent)
        {
            _createdResources.RemoveAll(resource => resource.Route == route && resource.Id == id);
        }
        return response;
    }

    /// <summary>
    /// Проверяет HTTP-статус и соответствующее ему поле status в Problem Details
    /// </summary>
    protected static async Task AssertProblemStatusAsync(
        HttpResponseMessage response,
        HttpStatusCode expectedStatus,
        CancellationToken cancellationToken)
    {
        Assert.Equal(expectedStatus, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>(
            TestJson.Options,
            cancellationToken);
        Assert.Equal((int)expectedStatus, problem.GetProperty("status").GetInt32());
    }
}
