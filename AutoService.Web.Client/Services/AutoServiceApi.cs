using System.Globalization;
using System.Net.Http.Json;
using System.Text.Json.Serialization.Metadata;
using AutoService.Contracts;

namespace AutoService.Web.Client.Services;

internal sealed class AutoServiceApi(HttpClient http)
{
    private static readonly ApiJsonContext Json = ApiJsonContext.Default;

    public CrudApi<OrderResponse, OrderInput, OrderInput> Orders { get; } =
        new(http, "api/orders", Json.OrderResponse, Json.OrderResponseArray, Json.OrderInput, Json.OrderInput);

    public CrudApi<CarResponse, CreateCarInput, UpdateCarInput> Cars { get; } =
        new(http, "api/cars", Json.CarResponse, Json.CarResponseArray, Json.CreateCarInput, Json.UpdateCarInput);

    public CrudApi<ClientResponse, ClientInput, ClientInput> Clients { get; } =
        new(http, "api/clients", Json.ClientResponse, Json.ClientResponseArray, Json.ClientInput, Json.ClientInput);

    public CrudApi<MechanicResponse, MechanicInput, MechanicInput> Mechanics { get; } =
        new(http, "api/mechanics", Json.MechanicResponse, Json.MechanicResponseArray, Json.MechanicInput, Json.MechanicInput);

    public CrudApi<WorkTypeResponse, WorkTypeInput, WorkTypeInput> WorkTypes { get; } =
        new(http, "api/work-types", Json.WorkTypeResponse, Json.WorkTypeResponseArray, Json.WorkTypeInput, Json.WorkTypeInput);

    public async Task UpdateOrderDatesAsync(int id, OrderDatesInput dates, CancellationToken cancellationToken = default)
    {
        using var response = await http.PatchAsJsonAsync($"api/orders/{id}/dates", dates, Json.OrderDatesInput, cancellationToken);
        await ApiResponse.EnsureSuccessAsync(response, cancellationToken);
    }

    public Task<MechanicResponse[]> GetMechanicsByWorkTypeAsync(int id)
    {
        return GetAsync($"api/reports/work-types/{id}/mechanics", Json.MechanicResponseArray);
    }

    public Task<ClientResponse[]> GetClientsByMechanicAsync(int id)
    {
        return GetAsync($"api/reports/mechanics/{id}/clients", Json.ClientResponseArray);
    }

    public Task<RepeatClientResponse[]> GetRepeatClientsAsync(DateTimeOffset referenceDate)
    {
        var date = Uri.EscapeDataString(referenceDate.ToString("O", CultureInfo.InvariantCulture));
        return GetAsync($"api/reports/repeat-clients?referenceDate={date}", Json.RepeatClientResponseArray);
    }

    public Task<OrderCostResponse> GetOrderCostAsync(int id, CancellationToken cancellationToken = default)
    {
        return GetAsync($"api/reports/orders/{id}/cost", Json.OrderCostResponse, cancellationToken);
    }

    public Task<FrequentWorkTypeResponse[]> GetTopWorkTypesAsync()
    {
        return GetAsync("api/reports/work-types/top", Json.FrequentWorkTypeResponseArray);
    }

    private async Task<T> GetAsync<T>(
        string path, JsonTypeInfo<T> typeInfo, CancellationToken cancellationToken = default) where T : class
    {
        using var response = await http.GetAsync(path, cancellationToken);
        return await ApiResponse.ReadAsync(response, typeInfo, cancellationToken);
    }
}
