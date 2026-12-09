using System.Net.Http.Json;
using System.Text.Json;

namespace Vet.Client.Services;

/// <summary>Выполняет запросы к Vet API</summary>
/// <param name="httpClient">HTTP-клиент для обращения к Vet API</param>
internal sealed class VetApiClient(HttpClient httpClient)
{
    /// <summary>Создаёт запись</summary>
    /// <typeparam name="T">Тип данных запроса</typeparam>
    /// <param name="path">Маршрут коллекции</param>
    /// <param name="item">Данные новой записи</param>
    /// <returns>Задача отправки запроса</returns>
    public async Task CreateAsync<T>(string path, T item)
    {
        using var response = await httpClient.PostAsJsonAsync(path, item);
        await EnsureSuccessAsync(response);
    }

    /// <summary>Обновляет запись</summary>
    /// <typeparam name="T">Тип данных запроса</typeparam>
    /// <param name="path">Маршрут записи</param>
    /// <param name="item">Обновлённые данные</param>
    /// <returns>Задача отправки запроса</returns>
    public async Task UpdateAsync<T>(string path, T item)
    {
        using var response = await httpClient.PutAsJsonAsync(path, item);
        await EnsureSuccessAsync(response);
    }

    /// <summary>Удаляет запись</summary>
    /// <param name="path">Маршрут записи</param>
    /// <returns>Задача отправки запроса</returns>
    public async Task DeleteAsync(string path)
    {
        using var response = await httpClient.DeleteAsync(path);
        await EnsureSuccessAsync(response);
    }

    /// <summary>Получает данные по маршруту</summary>
    /// <typeparam name="T">Тип ожидаемого ответа</typeparam>
    /// <param name="path">Маршрут запроса</param>
    /// <returns>Данные ответа</returns>
    public async Task<T> GetAsync<T>(string path)
    {
        using var response = await httpClient.GetAsync(path);
        await EnsureSuccessAsync(response);
        return await response.Content.ReadFromJsonAsync<T>()
            ?? throw new JsonException("API вернул пустой ответ");
    }

    private static async Task EnsureSuccessAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
        }

        var message = $"API вернул ошибку HTTP {(int)response.StatusCode}";
        if (response.Content.Headers.ContentType?.MediaType is "application/problem+json" or "application/json")
        {
            try
            {
                var problem = await response.Content.ReadFromJsonAsync<ApiProblem>();
                var errors = problem?.Errors?.Values.SelectMany(messages => messages).ToArray();
                message = errors is { Length: > 0 }
                    ? string.Join(" ", errors)
                    : problem?.Detail ?? problem?.Title ?? message;
            }
            catch (JsonException)
            {
            }
        }

        throw new HttpRequestException(message, null, response.StatusCode);
    }

    private sealed record ApiProblem(string? Title, string? Detail, Dictionary<string, string[]>? Errors);
}
