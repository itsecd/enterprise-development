using FoodDelivery.Application.Contracts.Orders;
using Microsoft.AspNetCore.Mvc;

namespace FoodDelivery.Api.Controllers;

/// <summary>
/// Контроллер управления заказами.
/// </summary>
/// <param name="orderService">Сервис управления заказами.</param>
/// <param name="logger">Логгер контроллера заказов.</param>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class OrdersController(
    IOrderService orderService,
    ILogger<OrdersController> logger) : ControllerBase
{
    /// <summary>
    /// Возвращает список всех заказов.
    /// </summary>
    /// <returns>Коллекция заказов.</returns>
    [HttpGet]
    [EndpointSummary("Получить все заказы")]
    [EndpointDescription("Возвращает список всех заказов с клиентами, ресторанами, позициями и итоговой суммой.")]
    [ProducesResponseType<IReadOnlyList<OrderDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<OrderDto>>> GetAll()
    {
        logger.LogInformation("Запрос на получение списка всех заказов.");
        var orders = await orderService.GetAllAsync();
        logger.LogInformation("Возвращено заказов: {Count}.", orders.Count);
        return Ok(orders);
    }

    /// <summary>
    /// Возвращает заказ по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор заказа.</param>
    /// <returns>Найденный заказ.</returns>
    [HttpGet("{id:int}")]
    [EndpointSummary("Получить заказ по ID")]
    [EndpointDescription("Возвращает полную информацию о заказе по его идентификатору.")]
    [ProducesResponseType<OrderDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OrderDto>> Get(int id)
    {
        logger.LogInformation("Запрос на получение заказа с ID {OrderId}.", id);
        var order = await orderService.GetAsync(id);
        return Ok(order);
    }

    /// <summary>
    /// Создаёт новый заказ.
    /// </summary>
    /// <param name="dto">Данные нового заказа.</param>
    /// <returns>Созданный заказ.</returns>
    [HttpPost]
    [EndpointSummary("Создать заказ")]
    [EndpointDescription("Оформляет новый заказ с проверкой существования клиента, ресторана и блюд.")]
    [ProducesResponseType<OrderDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OrderDto>> Create([FromBody] OrderCreateUpdateDto dto)
    {
        logger.LogInformation(
            "Запрос на создание заказа (ClientId={ClientId}, RestaurantId={RestaurantId}, ItemsCount={ItemsCount}).",
            dto.ClientId,
            dto.RestaurantId,
            dto.Items.Count);
        var created = await orderService.CreateAsync(dto);
        logger.LogInformation("Заказ с ID {OrderId} успешно создан (TotalAmount={TotalAmount}).", created.Id, created.TotalAmount);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    /// <summary>
    /// Обновляет существующий заказ.
    /// </summary>
    /// <param name="id">Идентификатор заказа.</param>
    /// <param name="dto">Обновлённые данные заказа.</param>
    /// <returns>Обновлённый заказ.</returns>
    [HttpPut("{id:int}")]
    [EndpointSummary("Обновить заказ")]
    [EndpointDescription("Обновляет параметры и состав позиций существующего заказа.")]
    [ProducesResponseType<OrderDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OrderDto>> Update(int id, [FromBody] OrderCreateUpdateDto dto)
    {
        logger.LogInformation("Запрос на обновление заказа с ID {OrderId}.", id);
        var updated = await orderService.UpdateAsync(id, dto);
        logger.LogInformation("Заказ с ID {OrderId} успешно обновлён.", id);
        return Ok(updated);
    }

    /// <summary>
    /// Удаляет заказ по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор удаляемого заказа.</param>
    /// <returns>Результат удаления без содержимого.</returns>
    [HttpDelete("{id:int}")]
    [EndpointSummary("Удалить заказ")]
    [EndpointDescription("Удаляет заказ и связанные с ним позиции по идентификатору.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        logger.LogInformation("Запрос на удаление заказа с ID {OrderId}.", id);
        await orderService.DeleteAsync(id);
        logger.LogInformation("Заказ с ID {OrderId} успешно удалён.", id);
        return NoContent();
    }
}
