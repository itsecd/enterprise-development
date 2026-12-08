using FoodDelivery.Application.Contracts.Restaurants;
using Microsoft.AspNetCore.Mvc;

namespace FoodDelivery.Api.Controllers;

/// <summary>
/// Контроллер управления ресторанами-партнёрами.
/// </summary>
/// <param name="restaurantService">Сервис управления ресторанами.</param>
/// <param name="logger">Логгер контроллера ресторанов.</param>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class RestaurantsController(
    IRestaurantService restaurantService,
    ILogger<RestaurantsController> logger) : ControllerBase
{
    /// <summary>
    /// Возвращает список всех ресторанов.
    /// </summary>
    /// <returns>Коллекция ресторанов.</returns>
    [HttpGet]
    [EndpointSummary("Получить все рестораны")]
    [EndpointDescription("Возвращает список всех ресторанов-партнёров службы доставки.")]
    [ProducesResponseType<IReadOnlyList<RestaurantDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<RestaurantDto>>> GetAll()
    {
        logger.LogInformation("Запрос на получение списка всех ресторанов.");
        var restaurants = await restaurantService.GetAllAsync();
        logger.LogInformation("Возвращено ресторанов: {Count}.", restaurants.Count);
        return Ok(restaurants);
    }

    /// <summary>
    /// Возвращает ресторан по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор ресторана.</param>
    /// <returns>Найденный ресторан.</returns>
    [HttpGet("{id:int}")]
    [EndpointSummary("Получить ресторан по ID")]
    [EndpointDescription("Возвращает данные ресторана по его идентификатору.")]
    [ProducesResponseType<RestaurantDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RestaurantDto>> Get(int id)
    {
        logger.LogInformation("Запрос на получение ресторана с ID {RestaurantId}.", id);
        var restaurant = await restaurantService.GetAsync(id);
        return Ok(restaurant);
    }

    /// <summary>
    /// Создаёт новый ресторан.
    /// </summary>
    /// <param name="dto">Данные нового ресторана.</param>
    /// <returns>Созданный ресторан.</returns>
    [HttpPost]
    [EndpointSummary("Создать ресторан")]
    [EndpointDescription("Добавляет нового ресторана-партнёра в базу данных.")]
    [ProducesResponseType<RestaurantDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<RestaurantDto>> Create([FromBody] RestaurantCreateUpdateDto dto)
    {
        logger.LogInformation("Запрос на создание ресторана {RestaurantName}.", dto.Name);
        var created = await restaurantService.CreateAsync(dto);
        logger.LogInformation("Ресторан с ID {RestaurantId} успешно создан.", created.Id);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    /// <summary>
    /// Обновляет данные существующего ресторана.
    /// </summary>
    /// <param name="id">Идентификатор ресторана.</param>
    /// <param name="dto">Обновлённые данные ресторана.</param>
    /// <returns>Обновлённый ресторан.</returns>
    [HttpPut("{id:int}")]
    [EndpointSummary("Обновить ресторан")]
    [EndpointDescription("Обновляет название, адрес, рейтинг и часы работы ресторана.")]
    [ProducesResponseType<RestaurantDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RestaurantDto>> Update(int id, [FromBody] RestaurantCreateUpdateDto dto)
    {
        logger.LogInformation("Запрос на обновление ресторана с ID {RestaurantId}.", id);
        var updated = await restaurantService.UpdateAsync(id, dto);
        logger.LogInformation("Ресторан с ID {RestaurantId} успешно обновлён.", id);
        return Ok(updated);
    }

    /// <summary>
    /// Удаляет ресторан по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор удаляемого ресторана.</param>
    /// <returns>Результат удаления без содержимого.</returns>
    [HttpDelete("{id:int}")]
    [EndpointSummary("Удалить ресторан")]
    [EndpointDescription("Удаляет ресторан, если на него не ссылаются существующие заказы.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id)
    {
        logger.LogInformation("Запрос на удаление ресторана с ID {RestaurantId}.", id);
        await restaurantService.DeleteAsync(id);
        logger.LogInformation("Ресторан с ID {RestaurantId} успешно удалён.", id);
        return NoContent();
    }
}
