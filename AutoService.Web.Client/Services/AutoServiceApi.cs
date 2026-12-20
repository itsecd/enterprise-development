using System.Globalization;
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

    public Task<OrderResponse> GetOrderAsync(int id, CancellationToken cancellationToken = default)
    {
        return GetAsync($"api/orders/{id}", ApiJsonContext.Default.OrderResponse, cancellationToken);
    }

    public async Task UpdateOrderDatesAsync(int id, OrderDatesInput dates, CancellationToken cancellationToken = default)
    {
        using var response = await http.PatchAsJsonAsync($"api/orders/{id}/dates", dates, ApiJsonContext.Default.OrderDatesInput, cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);
    }

    public Task<WorkTypeResponse[]> GetWorkTypesAsync(CancellationToken cancellationToken = default)
    {
        return GetAsync("api/work-types", ApiJsonContext.Default.WorkTypeResponseArray, cancellationToken);
    }

    public Task<MechanicResponse[]> GetMechanicsByWorkTypeAsync(int id)
    {
        return GetAsync($"api/reports/work-types/{id}/mechanics", ApiJsonContext.Default.MechanicResponseArray, default);
    }

    public Task<ClientResponse[]> GetClientsByMechanicAsync(int id)
    {
        return GetAsync($"api/reports/mechanics/{id}/clients", ApiJsonContext.Default.ClientResponseArray, default);
    }

    public Task<RepeatClientResponse[]> GetRepeatClientsAsync(DateTimeOffset referenceDate)
    {
        var date = Uri.EscapeDataString(referenceDate.ToString("O", CultureInfo.InvariantCulture));
        return GetAsync($"api/reports/repeat-clients?referenceDate={date}", ApiJsonContext.Default.RepeatClientResponseArray, default);
    }

    public Task<OrderCostResponse> GetOrderCostAsync(int id, CancellationToken cancellationToken = default)
    {
        return GetAsync($"api/reports/orders/{id}/cost", ApiJsonContext.Default.OrderCostResponse, cancellationToken);
    }

    public Task<FrequentWorkTypeResponse[]> GetTopWorkTypesAsync()
    {
        return GetAsync("api/reports/work-types/top", ApiJsonContext.Default.FrequentWorkTypeResponseArray, default);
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
