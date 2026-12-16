using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace FoodDelivery.Client.Services;

/// <summary>
/// HTTP-клиент для взаимодействия с REST API службы доставки еды
/// </summary>
public class FoodDeliveryApiClient(HttpClient httpClient)
{
    private static readonly JsonSerializerOptions _jsonOptions = CreateJsonOptions();

    /// <summary>
    /// Получение списка элементов по указанному маршруту
    /// </summary>
    public async Task<IList<T>> GetListAsync<T>(string path)
    {
        using var response = await httpClient.GetAsync(path);
        if (response.StatusCode == HttpStatusCode.NoContent)
        {
            return [];
        }

        await EnsureSuccessAsync(response);
        return await response.Content.ReadFromJsonAsync<List<T>>(_jsonOptions) ?? [];
    }

    /// <summary>
    /// Получение одного элемента по маршруту с поддержкой пустого ответа 204
    /// </summary>
    public async Task<T?> GetOrDefaultAsync<T>(string path)
    {
        using var response = await httpClient.GetAsync(path);
        if (response.StatusCode == HttpStatusCode.NoContent)
        {
            return default;
        }

        await EnsureSuccessAsync(response);
        return await response.Content.ReadFromJsonAsync<T>(_jsonOptions);
    }

    /// <summary>
    /// Создание новой записи через POST-запрос
    /// </summary>
    public async Task<TResponse?> CreateAsync<TRequest, TResponse>(string path, TRequest payload)
    {
        using var response = await httpClient.PostAsJsonAsync(path, payload, _jsonOptions);
        await EnsureSuccessAsync(response);
        return await response.Content.ReadFromJsonAsync<TResponse>(_jsonOptions);
    }

    /// <summary>
    /// Обновление существующей записи через PUT-запрос
    /// </summary>
    public async Task<TResponse?> UpdateAsync<TRequest, TResponse>(string path, TRequest payload)
    {
        using var response = await httpClient.PutAsJsonAsync(path, payload, _jsonOptions);
        await EnsureSuccessAsync(response);
        return await response.Content.ReadFromJsonAsync<TResponse>(_jsonOptions);
    }

    /// <summary>
    /// Удаление записи через DELETE-запрос
    /// </summary>
    public async Task DeleteAsync(string path)
    {
        using var response = await httpClient.DeleteAsync(path);
        await EnsureSuccessAsync(response);
    }

    private static JsonSerializerOptions CreateJsonOptions()
    {
        var options = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        options.Converters.Add(new JsonStringEnumConverter());
        return options;
    }

    private static async Task EnsureSuccessAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
        }

        var message = $"Сервер вернул ошибку HTTP {(int)response.StatusCode}";
        var raw = (await response.Content.ReadAsStringAsync()).Trim();

        if (!string.IsNullOrWhiteSpace(raw))
        {
            var mediaType = response.Content.Headers.ContentType?.MediaType;
            if (mediaType is "application/problem+json" or "application/json")
            {
                try
                {
                    var problem = JsonSerializer.Deserialize<ApiProblemDetails>(raw, _jsonOptions);
                    var validationErrors = problem?.Errors?.Values.SelectMany(list => list).ToArray();
                    if (validationErrors is { Length: > 0 })
                    {
                        message = string.Join(" ", validationErrors);
                    }
                    else if (!string.IsNullOrWhiteSpace(problem?.Detail))
                    {
                        message = problem.Detail;
                    }
                    else if (!string.IsNullOrWhiteSpace(problem?.Title))
                    {
                        message = problem.Title;
                    }
                }
                catch (JsonException)
                {
                    message = raw.Trim('"');
                }
            }
            else
            {
                message = raw.Trim('"');
            }
        }

        throw new HttpRequestException(message, null, response.StatusCode);
    }

    private sealed record ApiProblemDetails(string? Title, string? Detail, Dictionary<string, string[]>? Errors);
}
