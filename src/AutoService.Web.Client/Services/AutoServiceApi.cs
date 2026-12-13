using System.Globalization;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using AutoService.Contracts.Dtos;

namespace AutoService.Web.Client.Services;

internal sealed class AutoServiceApi(HttpClient http)
{
    public Task<OrderDto[]> GetOrdersAsync() => ReadAsync("api/orders", ApiJsonContext.Default.OrderDtoArray);
    public Task<CarDto[]> GetCarsAsync() => ReadAsync("api/cars", ApiJsonContext.Default.CarDtoArray);
    public Task<ClientDto[]> GetClientsAsync() => ReadAsync("api/clients", ApiJsonContext.Default.ClientDtoArray);
    public Task<MechanicDto[]> GetMechanicsAsync() => ReadAsync("api/mechanics", ApiJsonContext.Default.MechanicDtoArray);
    public Task<WorkTypeDto[]> GetWorksAsync() => ReadAsync("api/work-types", ApiJsonContext.Default.WorkTypeDtoArray);

    public Task<OrderDto> GetOrderAsync(int id) => ReadAsync($"api/orders/{id}", ApiJsonContext.Default.OrderDto);
    public Task<ClientDto> GetOrderClientAsync(int id) => ReadAsync($"api/orders/{id}/client", ApiJsonContext.Default.ClientDto);
    public Task<CarDto> GetOrderCarAsync(int id) => ReadAsync($"api/orders/{id}/car", ApiJsonContext.Default.CarDto);
    public Task<MechanicDto> GetOrderMechanicAsync(int id) => ReadAsync($"api/orders/{id}/mechanic", ApiJsonContext.Default.MechanicDto);
    public Task<WorkTypeDto[]> GetOrderWorksAsync(int id) => ReadAsync($"api/orders/{id}/work-types", ApiJsonContext.Default.WorkTypeDtoArray);

    public Task<WorkFrequencyDto[]> GetFrequentWorksAsync() =>
        ReadAsync("api/analytics/most-frequent-work-types", ApiJsonContext.Default.WorkFrequencyDtoArray);

    public Task<RepeatVisitDto[]> GetRepeatVisitsAsync(DateTimeOffset date) =>
        ReadAsync("api/analytics/repeat-visits?reportDate=" + Uri.EscapeDataString(date.ToString("O", CultureInfo.InvariantCulture)),
            ApiJsonContext.Default.RepeatVisitDtoArray);

    public Task<OrderCostDto> GetOrderCostAsync(int id) =>
        ReadAsync($"api/orders/{id}/total-cost", ApiJsonContext.Default.OrderCostDto);

    public Task<MechanicDto[]> GetWorkMechanicsAsync(int id) =>
        ReadAsync($"api/work-types/{id}/mechanics", ApiJsonContext.Default.MechanicDtoArray);

    public Task<ClientDto[]> GetMechanicClientsAsync(int id) =>
        ReadAsync($"api/mechanics/{id}/clients", ApiJsonContext.Default.ClientDtoArray);

    public async Task UpdateOrderAsync(int id, OrderRequest order)
    {
        using var content = JsonContent.Create(order, ApiJsonContext.Default.OrderRequest);
        using var response = await http.PutAsync($"api/orders/{id}", content);
        await EnsureSuccessAsync(response);
    }

    private async Task<T> ReadAsync<T>(string path, JsonTypeInfo<T> type) where T : class
    {
        using var response = await http.GetAsync(path);
        await EnsureSuccessAsync(response);
        try
        {
            return await response.Content.ReadFromJsonAsync(type) ?? throw new HttpRequestException("Сервер вернул пустой ответ.");
        }
        catch (JsonException error)
        {
            throw new HttpRequestException("Сервер вернул ответ в неожиданном формате.", error);
        }
    }

    private static async Task EnsureSuccessAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
        }

        var message = response.StatusCode switch
        {
            HttpStatusCode.NotFound => "Запись не найдена.",
            HttpStatusCode.Conflict => "Данные были изменены или используются другой записью.",
            HttpStatusCode.BadRequest => "Проверьте введённые данные.",
            _ => $"Запрос завершился ошибкой ({(int)response.StatusCode})."
        };
        if ((int)response.StatusCode < 500 && response.Content.Headers.ContentType?.MediaType == "application/problem+json")
        {
            try
            {
                var problem = await response.Content.ReadFromJsonAsync(ApiJsonContext.Default.ApiProblem);
                var validation = problem?.Errors?.Values.SelectMany(errors => errors).FirstOrDefault();
                message = validation ?? problem?.Detail ?? message;
            }
            catch (JsonException)
            {
                // Если тело ошибки недоступно, достаточно сообщения по коду ответа.
            }
        }

        throw new HttpRequestException(message, null, response.StatusCode);
    }
}
