using System.Net.Http.Json;
using System.Text.Json;
using TransportCompany.Contracts.Dto;

namespace TransportCompany.Client.Services;

public sealed class TransportApiClient(HttpClient httpClient)
{
    public async Task<IReadOnlyList<T>> GetListAsync<T>(string path, CancellationToken cancellationToken = default)
    {
        return await httpClient.GetFromJsonAsync<List<T>>(path, cancellationToken)
            ?? throw new JsonException("API вернул пустой ответ");
    }

    public async Task CreateTripAsync(TripEditDto trip, CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PostAsJsonAsync("api/Trip", trip, cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);
    }

    public async Task DeleteTripAsync(int id, CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.DeleteAsync($"api/Trip/{id}", cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);
    }

    public async Task UpdateTripAsync(int id, TripEditDto trip, CancellationToken cancellationToken = default)
    {
        using var response = await httpClient.PutAsJsonAsync($"api/Trip/{id}", trip, cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);
    }

    private static async Task EnsureSuccessAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
        }

        var details = await response.Content.ReadAsStringAsync(cancellationToken);
        throw new HttpRequestException(
            string.IsNullOrWhiteSpace(details) ? $"Ошибка API: {(int)response.StatusCode}" : details,
            null,
            response.StatusCode);
    }
}
