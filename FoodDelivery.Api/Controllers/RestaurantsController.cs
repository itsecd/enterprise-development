using FoodDelivery.Application.Contracts.Restaurants;
using Microsoft.AspNetCore.Mvc;

namespace FoodDelivery.Api.Controllers;

/// <summary>
/// Контроллер управления ресторанами-партнёрами.
/// </summary>
/// <param name="restaurantService">Сервис управления ресторанами.</param>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class RestaurantsController(IRestaurantService restaurantService) : ControllerBase
{
    /// <summary>
    /// Возвращает список всех ресторанов.
    /// </summary>
    /// <returns>Коллекция ресторанов.</returns>
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<RestaurantDto>>(StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyList<RestaurantDto>> GetAll()
    {
        return Ok(restaurantService.GetAll());
    }

    /// <summary>
    /// Возвращает ресторан по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор ресторана.</param>
    /// <returns>Найденный ресторан.</returns>
    [HttpGet("{id:int}")]
    [ProducesResponseType<RestaurantDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public ActionResult<RestaurantDto> Get(int id)
    {
        return Ok(restaurantService.Get(id));
    }

    /// <summary>
    /// Создаёт новый ресторан.
    /// </summary>
    /// <param name="dto">Данные нового ресторана.</param>
    /// <returns>Созданный ресторан.</returns>
    [HttpPost]
    [ProducesResponseType<RestaurantDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public ActionResult<RestaurantDto> Create([FromBody] RestaurantCreateUpdateDto dto)
    {
        var created = restaurantService.Create(dto);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    /// <summary>
    /// Обновляет данные существующего ресторана.
    /// </summary>
    /// <param name="id">Идентификатор ресторана.</param>
    /// <param name="dto">Обновлённые данные ресторана.</param>
    /// <returns>Обновлённый ресторан.</returns>
    [HttpPut("{id:int}")]
    [ProducesResponseType<RestaurantDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public ActionResult<RestaurantDto> Update(int id, [FromBody] RestaurantCreateUpdateDto dto)
    {
        return Ok(restaurantService.Update(id, dto));
    }

    /// <summary>
    /// Удаляет ресторан по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор удаляемого ресторана.</param>
    /// <returns>Результат удаления без содержимого.</returns>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public IActionResult Delete(int id)
    {
        restaurantService.Delete(id);
        return NoContent();
    }
}
