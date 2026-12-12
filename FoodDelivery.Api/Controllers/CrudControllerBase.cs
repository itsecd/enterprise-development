using FoodDelivery.Application.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace FoodDelivery.Api.Controllers;

/// <summary>
/// Базовый тонкий CRUD-контроллер.
/// </summary>
/// <typeparam name="TDto">Тип DTO сущности.</typeparam>
/// <typeparam name="TCreateUpdateDto">Тип DTO для создания и обновления.</typeparam>
/// <typeparam name="TService">Тип прикладного сервиса.</typeparam>
/// <param name="service">Прикладной CRUD-сервис.</param>
[ApiController]
[Route("api/[controller]")]
public abstract class CrudControllerBase<TDto, TCreateUpdateDto, TService>(TService service) : ControllerBase
    where TDto : class, IHasId<int>
    where TCreateUpdateDto : class
    where TService : IApplicationService<TDto, TCreateUpdateDto, int>
{
    /// <summary>
    /// Прикладной сервис сущности.
    /// </summary>
    protected TService Service { get; } = service;

    /// <summary>
    /// Возвращает все сущности.
    /// </summary>
    /// <param name="ct">Токен отмены операции.</param>
    [HttpGet]
    [EndpointSummary("Получить список всех записей")]
    [EndpointDescription("Возвращает полную коллекцию записей данного ресурса из базы данных.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<TDto>>> GetAll(CancellationToken ct)
    {
        var items = await Service.GetAll(ct);
        return Ok(items);
    }

    /// <summary>
    /// Возвращает сущность по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор сущности.</param>
    /// <param name="ct">Токен отмены операции.</param>
    [HttpGet("{id:int}")]
    [EndpointSummary("Получить запись по идентификатору")]
    [EndpointDescription("Возвращает одну запись по её уникальному идентификатору или 404, если запись не найдена.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TDto>> GetById(int id, CancellationToken ct)
    {
        var item = await Service.Get(id, ct);
        return Ok(item);
    }

    /// <summary>
    /// Создает новую сущность.
    /// </summary>
    /// <param name="dto">Данные для создания сущности.</param>
    /// <param name="ct">Токен отмены операции.</param>
    [HttpPost]
    [EndpointSummary("Создать новую запись")]
    [EndpointDescription("Валидирует входной DTO, сохраняет новую запись в базе данных и возвращает её представление с присвоенным Id.")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TDto>> Create([FromBody] TCreateUpdateDto dto, CancellationToken ct)
    {
        var created = await Service.Create(dto, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>
    /// Обновляет существующую сущность.
    /// </summary>
    /// <param name="id">Идентификатор обновляемой сущности.</param>
    /// <param name="dto">Новые данные сущности.</param>
    /// <param name="ct">Токен отмены операции.</param>
    [HttpPut("{id:int}")]
    [EndpointSummary("Обновить существующую запись")]
    [EndpointDescription("Обновляет поля существующей записи по идентификатору из маршрута и сохраняет изменения в базе данных.")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<TDto>> Update(int id, [FromBody] TCreateUpdateDto dto, CancellationToken ct)
    {
        var updated = await Service.Update(id, dto, ct);
        return Ok(updated);
    }

    /// <summary>
    /// Удаляет сущность по идентификатору.
    /// </summary>
    /// <param name="id">Идентификатор удаляемой сущности.</param>
    /// <param name="ct">Токен отмены операции.</param>
    [HttpDelete("{id:int}")]
    [EndpointSummary("Удалить запись")]
    [EndpointDescription("Удаляет запись по идентификатору. Возвращает 409 Conflict, если на запись ссылаются другие сущности.")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await Service.Delete(id, ct);
        return NoContent();
    }
}
