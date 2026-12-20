using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using AutoService.Contracts;

namespace AutoService.Web.Client.Services;

internal sealed class AutoServiceApi(HttpClient http)
{
    public Task<OrderResponse[]> GetOrdersAsync(CancellationToken cancellationToken = default)
    {
        return GetAsync("api/orders", ApiJsonContext.Default.OrderResponseArray, cancellationToken);
    }

    public Task<CarResponse[]> GetCarsAsync(CancellationToken cancellationToken = default)
    {
        return GetAsync("api/cars", ApiJsonContext.Default.CarResponseArray, cancellationToken);
    }

    public Task<ClientResponse[]> GetClientsAsync(CancellationToken cancellationToken = default)
    {
        return GetAsync("api/clients", ApiJsonContext.Default.ClientResponseArray, cancellationToken);
    }

    public Task<MechanicResponse[]> GetMechanicsAsync(CancellationToken cancellationToken = default)
    {
        return GetAsync("api/mechanics", ApiJsonContext.Default.MechanicResponseArray, cancellationToken);
    }

    private async Task<T> GetAsync<T>(string path, JsonTypeInfo<T> typeInfo, CancellationToken cancellationToken) where T : class
    {
        using var response = await http.GetAsync(path, cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);

        return await response.Content.ReadFromJsonAsync(typeInfo, cancellationToken)
            ?? throw new HttpRequestException("API вернул пустой ответ.");
    }

    private static async Task EnsureSuccessAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
        }

        var message = $"API вернул HTTP {(int)response.StatusCode}.";
        try
        {
            await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
            using var problem = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);
            if (problem.RootElement.TryGetProperty("detail", out var detail) && detail.ValueKind == JsonValueKind.String)
            {
                message = detail.GetString() ?? message;
            }
        }
        catch (JsonException)
        {
        }

        throw new HttpRequestException(message, inner: null, response.StatusCode);
    }
}
