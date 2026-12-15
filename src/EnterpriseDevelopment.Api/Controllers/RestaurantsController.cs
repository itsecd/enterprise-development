using EnterpriseDevelopment.Application.Interfaces;
using EnterpriseDevelopment.Contracts.DTOs.Restaurants;
using Microsoft.AspNetCore.Mvc;

namespace EnterpriseDevelopment.Api.Controllers;

/// <summary>
/// Контроллер для управления ресторанами
/// </summary>
[ApiController]
[Route("restaurants")]
public class RestaurantsController(
    IRestaurantService service,
    ILogger<RestaurantsController> logger) : ControllerBase
{
    /// <summary>
    /// Получает все рестораны
    /// </summary>
    /// <returns>Список ресторанов</returns>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<RestaurantDto>>> GetAll()
    {
        logger.LogInformation("Запрошен список ресторанов");

        var restaurants = await service.GetAllAsync(HttpContext.RequestAborted);

        return Ok(restaurants);
    }

    /// <summary>
    /// Получает ресторан по идентификатору
    /// </summary>
    /// <param name="id">Идентификатор ресторана</param>
    /// <returns>Данные ресторана</returns>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<RestaurantDto>> GetById(int id)
    {
        logger.LogInformation("Запрошен ресторан с ID {RestaurantId}", id);

        var restaurant = await service.GetByIdAsync(id, HttpContext.RequestAborted);

        if (restaurant is null)
        {
            logger.LogWarning(
                "Ресторан с ID {RestaurantId} не найден", id);

            return NotFound();
        }

        return Ok(restaurant);
    }

    /// <summary>
    /// Создаёт ресторан
    /// </summary>
    /// <param name="dto">Данные нового ресторана</param>
    /// <returns>Данные созданного ресторана</returns>
    [HttpPost]
    public async Task<ActionResult<RestaurantDto>> Create(CreateRestaurantDto dto)
    {
        var restaurant = await service.CreateAsync(dto, HttpContext.RequestAborted);

        logger.LogInformation(
            "Создан ресторан с ID {RestaurantId}", restaurant.Id);

        return CreatedAtAction(
            nameof(GetById),
            new { id = restaurant.Id },
            restaurant);
    }

    /// <summary>
    /// Обновляет ресторан
    /// </summary>
    /// <param name="id">Идентификатор ресторана</param>
    /// <param name="dto">Новые данные ресторана</param>
    /// <returns>Результат обновления</returns>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateRestaurantDto dto)
    {
        if (!await service.UpdateAsync(id, dto, HttpContext.RequestAborted))
        {
            logger.LogWarning(
                "Ресторан с ID {RestaurantId} не найден", id);

            return NotFound();
        }

        logger.LogInformation(
            "Обновлён ресторан с ID {RestaurantId}", id);

        return NoContent();
    }

    /// <summary>
    /// Удаляет ресторан
    /// </summary>
    /// <param name="id">Идентификатор ресторана</param>
    /// <returns>Результат удаления</returns>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        if (!await service.DeleteAsync(id, HttpContext.RequestAborted))
        {
            var restaurant = await service.GetByIdAsync(id, HttpContext.RequestAborted);

            if (restaurant is null)
            {
                logger.LogWarning(
                    "Ресторан с ID {RestaurantId} не найден", id);

                return NotFound();
            }

            logger.LogWarning(
                "Нельзя удалить ресторан с ID {RestaurantId}, поскольку есть связанные блюда или заказы",
                id);

            return Conflict(
                "Нельзя удалить ресторан, у которого есть связанные блюда или заказы");
        }

        logger.LogInformation(
            "Удалён ресторан с ID {RestaurantId}", id);

        return NoContent();
    }
}
