using System.Net.Http.Json;
using System.Text.Json;

namespace BeautySalon.Client;

public sealed class SalonApi(HttpClient http)
{
    public async Task<T> GetAsync<T>(string path)
    {
        using var response = await http.GetAsync(path);
        await CheckResponseAsync(response);
        return await response.Content.ReadFromJsonAsync<T>()
            ?? throw new JsonException();
    }

    public async Task SaveAsync<T>(string path, int? id, T request)
    {
        using var response = id.HasValue
            ? await http.PutAsJsonAsync($"{path}/{id}", request)
            : await http.PostAsJsonAsync(path, request);

        await CheckResponseAsync(response);
    }

    public async Task DeleteAsync(string path, int id)
    {
        using var response = await http.DeleteAsync($"{path}/{id}");
        await CheckResponseAsync(response);
    }

    private static async Task CheckResponseAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
        }

        var message = $"Ошибка сервера ({(int)response.StatusCode})";
        if (response.Content.Headers.ContentType?.MediaType is "application/json" or "application/problem+json")
        {
            var problem = await response.Content.ReadFromJsonAsync<ApiProblem>();
            var errors = problem?.Errors?.Values.SelectMany(values => values).Distinct();
            message = errors?.Any() == true
                ? string.Join(" ", errors)
                : problem?.Detail ?? problem?.Title ?? message;
        }

        throw new HttpRequestException(message, null, response.StatusCode);
    }

    private sealed record ApiProblem(string? Title, string? Detail, Dictionary<string, string[]>? Errors);
}
