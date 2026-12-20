using System.Net.Http.Json;
using DryCleaning.Contracts.Dtos;

namespace DryCleaning.Web.Services;

/// <summary>
/// Клиентский HTTP-сервис для взаимодействия с REST API информационной системы химчистки
/// </summary>
/// <param name="http">Настроенный экземпляр HTTP-клиента с базовым адресом сервера</param>
public class DryCleaningApiClient(HttpClient http)
{
    #region Категории изделий

    /// <summary>
    /// Получает список всех категорий изделий
    /// </summary>
    /// <returns>Список категорий</returns>
    public async Task<List<CategoryDto>> GetCategoriesAsync() =>
        await http.GetFromJsonAsync<List<CategoryDto>>("api/categories") ?? [];

    /// <summary>
    /// Создает новую категорию изделий
    /// </summary>
    /// <param name="dto">Данные для создания категории</param>
    /// <returns>HTTP-ответ сервера</returns>
    public async Task<HttpResponseMessage> CreateCategoryAsync(CreateCategoryDto dto) =>
        await http.PostAsJsonAsync("api/categories", dto);

    /// <summary>
    /// Обновляет данные существующей категории изделий
    /// </summary>
    /// <param name="id">Идентификатор категории</param>
    /// <param name="dto">Обновленные данные категории</param>
    /// <returns>HTTP-ответ сервера</returns>
    public async Task<HttpResponseMessage> UpdateCategoryAsync(int id, UpdateCategoryDto dto) =>
        await http.PutAsJsonAsync($"api/categories/{id}", dto);

    /// <summary>
    /// Удаляет категорию изделий по идентификатору
    /// </summary>
    /// <param name="id">Идентификатор категории</param>
    /// <returns>HTTP-ответ сервера</returns>
    public async Task<HttpResponseMessage> DeleteCategoryAsync(int id) =>
        await http.DeleteAsync($"api/categories/{id}");

    #endregion

    #region Клиенты

    /// <summary>
    /// Получает список всех клиентов химчистки
    /// </summary>
    /// <returns>Список клиентов</returns>
    public async Task<List<ClientDto>> GetClientsAsync() =>
        await http.GetFromJsonAsync<List<ClientDto>>("api/clients") ?? [];

    /// <summary>
    /// Регистрирует нового клиента
    /// </summary>
    /// <param name="dto">Данные нового клиента</param>
    /// <returns>HTTP-ответ сервера</returns>
    public async Task<HttpResponseMessage> CreateClientAsync(CreateClientDto dto) =>
        await http.PostAsJsonAsync("api/clients", dto);

    /// <summary>
    /// Обновляет данные существующего клиента
    /// </summary>
    /// <param name="id">Идентификатор клиента</param>
    /// <param name="dto">Обновленные данные клиента</param>
    /// <returns>HTTP-ответ сервера</returns>
    public async Task<HttpResponseMessage> UpdateClientAsync(int id, UpdateClientDto dto) =>
        await http.PutAsJsonAsync($"api/clients/{id}", dto);

    /// <summary>
    /// Удаляет клиента по идентификатору
    /// </summary>
    /// <param name="id">Идентификатор клиента</param>
    /// <returns>HTTP-ответ сервера</returns>
    public async Task<HttpResponseMessage> DeleteClientAsync(int id) =>
        await http.DeleteAsync($"api/clients/{id}");

    #endregion

    #region Изделия

    /// <summary>
    /// Получает список всех изделий в каталоге
    /// </summary>
    /// <returns>Список изделий</returns>
    public async Task<List<ItemDto>> GetItemsAsync() =>
        await http.GetFromJsonAsync<List<ItemDto>>("api/items") ?? [];

    /// <summary>
    /// Добавляет новое изделие в каталог
    /// </summary>
    /// <param name="dto">Данные нового изделия</param>
    /// <returns>HTTP-ответ сервера</returns>
    public async Task<HttpResponseMessage> CreateItemAsync(CreateItemDto dto) =>
        await http.PostAsJsonAsync("api/items", dto);

    /// <summary>
    /// Обновляет данные существующего изделия
    /// </summary>
    /// <param name="id">Идентификатор изделия</param>
    /// <param name="dto">Обновленные данные изделия</param>
    /// <returns>HTTP-ответ сервера</returns>
    public async Task<HttpResponseMessage> UpdateItemAsync(int id, UpdateItemDto dto) =>
        await http.PutAsJsonAsync($"api/items/{id}", dto);

    /// <summary>
    /// Удаляет изделие по идентификатору
    /// </summary>
    /// <param name="id">Идентификатор изделия</param>
    /// <returns>HTTP-ответ сервера</returns>
    public async Task<HttpResponseMessage> DeleteItemAsync(int id) =>
        await http.DeleteAsync($"api/items/{id}");

    #endregion

    #region Заказы

    /// <summary>
    /// Получает список всех заказов химчистки
    /// </summary>
    /// <returns>Список заказов</returns>
    public async Task<List<OrderDto>> GetOrdersAsync() =>
        await http.GetFromJsonAsync<List<OrderDto>>("api/orders") ?? [];

    /// <summary>
    /// Оформляет новый заказ на чистку
    /// </summary>
    /// <param name="dto">Данные нового заказа</param>
    /// <returns>HTTP-ответ сервера</returns>
    public async Task<HttpResponseMessage> CreateOrderAsync(CreateOrderDto dto) =>
        await http.PostAsJsonAsync("api/orders", dto);

    /// <summary>
    /// Обновляет параметры или статус существующего заказа
    /// </summary>
    /// <param name="id">Идентификатор заказа</param>
    /// <param name="dto">Обновленные данные заказа</param>
    /// <returns>HTTP-ответ сервера</returns>
    public async Task<HttpResponseMessage> UpdateOrderAsync(int id, UpdateOrderDto dto) =>
        await http.PutAsJsonAsync($"api/orders/{id}", dto);

    /// <summary>
    /// Удаляет заказ по идентификатору
    /// </summary>
    /// <param name="id">Идентификатор заказа</param>
    /// <returns>HTTP-ответ сервера</returns>
    public async Task<HttpResponseMessage> DeleteOrderAsync(int id) =>
        await http.DeleteAsync($"api/orders/{id}");

    #endregion

    #region Аналитические запросы

    /// <summary>
    /// Получает список всех невыполненных заказов, находящихся в обработке
    /// </summary>
    /// <returns>Список заказов в обработке</returns>
    public async Task<List<OrderDto>> GetOrdersInProgressAsync() =>
        await http.GetFromJsonAsync<List<OrderDto>>("api/analytics/orders-in-progress") ?? [];

    /// <summary>
    /// Получает топ-5 клиентов по количеству заказов за указанный период
    /// </summary>
    /// <param name="startDate">Начальная дата периода фильтрации</param>
    /// <param name="endDate">Конечная дата периода фильтрации</param>
    /// <returns>Список ведущих клиентов за период</returns>
    public async Task<List<TopClientDto>> GetTopClientsAsync(DateTime? startDate, DateTime? endDate)
    {
        var query = new List<string>();
        if (startDate.HasValue)
            query.Add($"startDate={Uri.EscapeDataString(startDate.Value.ToString("yyyy-MM-dd"))}");
        if (endDate.HasValue)
            query.Add($"endDate={Uri.EscapeDataString(endDate.Value.ToString("yyyy-MM-dd"))}");

        var url = "api/analytics/top-clients" + (query.Count > 0 ? "?" + string.Join("&", query) : "");
        return await http.GetFromJsonAsync<List<TopClientDto>>(url) ?? [];
    }

    /// <summary>
    /// Получает клиентов с наибольшей длительностью выполнения заказов
    /// </summary>
    /// <returns>Список клиентов с самыми долгими заказами</returns>
    public async Task<List<ClientDto>> GetClientsWithLongestOrdersAsync() =>
        await http.GetFromJsonAsync<List<ClientDto>>("api/analytics/clients-with-longest-orders") ?? [];

    /// <summary>
    /// Получает наиболее популярные категории изделий среди клиентов
    /// </summary>
    /// <returns>Рейтинг самых популярных категорий</returns>
    public async Task<List<CategoryPopularityDto>> GetMostPopularCategoriesAsync() =>
        await http.GetFromJsonAsync<List<CategoryPopularityDto>>("api/analytics/categories-most-popular") ?? [];

    /// <summary>
    /// Получает наименее популярные категории изделий среди клиентов
    /// </summary>
    /// <returns>Рейтинг наименее популярных категорий</returns>
    public async Task<List<CategoryPopularityDto>> GetLeastPopularCategoriesAsync() =>
        await http.GetFromJsonAsync<List<CategoryPopularityDto>>("api/analytics/categories-least-popular") ?? [];

    /// <summary>
    /// Получает клиента с наибольшей общей суммой затрат на заказы
    /// </summary>
    /// <returns>Список с информацией о клиенте-лидере по затратам</returns>
    public async Task<List<TopSpendingClientDto>> GetTopSpendingClientAsync()
    {
        var response = await http.GetAsync("api/analytics/top-spending-client");
        if (!response.IsSuccessStatusCode)
            return [];
        return await response.Content.ReadFromJsonAsync<List<TopSpendingClientDto>>() ?? [];
    }

    #endregion
}
