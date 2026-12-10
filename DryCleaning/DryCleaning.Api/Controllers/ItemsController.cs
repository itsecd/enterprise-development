using DryCleaning.Contracts.Dtos;
using DryCleaning.Domain.Models;
using DryCleaning.Infrastructure.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DryCleaning.Api.Controllers;

/// <summary>
/// Контроллер изделий
/// </summary>
/// <param name="repository">Репозиторий изделий</param>
/// <param name="categoryRepository">Репозиторий категорий</param>
/// <param name="logger">Логгер контроллера изделий</param>
[ApiController]
[Route("api/[controller]")]
public class ItemsController(
    IItemRepository repository,
    ICategoryRepository categoryRepository,
    ILogger<ItemsController> logger) : ControllerBase
{
    /// <summary>
    /// Получить все изделия
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ItemDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<ItemDto>>> GetAll(CancellationToken ct)
    {
        logger.LogInformation("Запрос всего списка объектов(изделий)");
        var items = await repository.GetAllAsync(ct);
        var result = items.Select(i => new ItemDto(i.Id, i.Name, i.Material, i.CategoryId, i.Category.Name));
        return Ok(result);
    }

    /// <summary>
    /// Получить изделие по Id
    /// </summary>
    /// <param name="id">Уникальный идентификатор изделия</param>
    /// <param name="ct">Токен отмены</param>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ItemDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ItemDto>> GetById(int id, CancellationToken ct)
    {
        logger.LogInformation("Запрос конкретного объекта(изделия) из доступных");
        var item = await repository.GetByIdAsync(id, ct);
        if (item == null)
        {
            logger.LogWarning("Изделие с Id = {id} отсутствует", id);
            return NotFound(new { message = $"Изделие с Id = {id} не найдено" });
        }

        var result = new ItemDto(item.Id, item.Name, item.Material, item.CategoryId, item.Category.Name);
        return Ok(result);
    }

    /// <summary>
    /// Создать новое изделие
    /// </summary>
    /// <param name="dto">Данные для создания изделия</param>
    /// <param name="ct">Токен отмены</param>
    [HttpPost]
    [ProducesResponseType(typeof(ItemDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ItemDto>> Create([FromBody] CreateItemDto dto, CancellationToken ct)
    {
        logger.LogInformation("Создание нового объекта(изделия)");
        var category = await categoryRepository.GetByIdAsync(dto.CategoryId, ct);
        if (category == null)
        {
            logger.LogWarning("Категория с Id = {id} не существует", dto.CategoryId);
            return BadRequest(new { message = $"Категория с Id = {dto.CategoryId} не существует" });
        }

        var item = new Item
        {
            Name = dto.Name,
            Material = dto.Material,
            CategoryId = dto.CategoryId,
            Category = category
        };

        await repository.AddAsync(item, ct);

        var result = new ItemDto(item.Id, item.Name, item.Material, item.CategoryId, item.Category.Name);
        return CreatedAtAction(nameof(GetById), new { id = item.Id }, result);
    }

    /// <summary>
    /// Обновить изделие
    /// </summary>
    /// <param name="id">Уникальный идентификатор изделия</param>
    /// <param name="dto">Обновленные данные изделия</param>
    /// <param name="ct">Токен отмены</param>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateItemDto dto, CancellationToken ct)
    {
        logger.LogInformation("Обновление объекта(изделия)");
        var item = await repository.GetByIdAsync(id, ct);
        if (item == null)
        {
            logger.LogWarning("Изделие с Id = {id} отсутствует", id);
            return NotFound(new { message = $"Изделие с Id = {id} не найдено" });
        }

        var category = await categoryRepository.GetByIdAsync(dto.CategoryId, ct);
        if (category == null)
        {
            logger.LogWarning("Категория с Id = {id} не существует", dto.CategoryId);
            return BadRequest(new { message = $"Категория с Id = {dto.CategoryId} не существует" });
        }

        item.Name = dto.Name;
        item.Material = dto.Material;
        item.CategoryId = dto.CategoryId;
        item.Category = category;

        await repository.UpdateAsync(item, ct);
        return NoContent();
    }

    /// <summary>
    /// Удалить изделие
    /// </summary>
    /// <param name="id">Уникальный идентификатор изделия</param>
    /// <param name="ct">Токен отмены</param>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        logger.LogInformation("Удаление объекта(изделия)");
        var item = await repository.GetByIdAsync(id, ct);
        if (item == null)
        {
            logger.LogWarning("Изделие с Id = {id} отсутствует", id);
            return NotFound(new { message = $"Изделие с Id = {id} не найдено" });
        }

        try
        {
            await repository.DeleteAsync(id, ct);
            return NoContent();
        }
        catch (DbUpdateException)
        {
            logger.LogWarning("Невозможно удалить изделие с Id = {id}, так как оно используется в заказах", id);
            return Conflict(new { message = $"Невозможно удалить изделие с Id = {id}, так как оно используется в заказах" });
        }
    }
}
