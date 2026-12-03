using FoodDelivery.Contracts.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MySqlConnector;

namespace FoodDelivery.Api.Controllers;

/// <summary>
/// Базовый контроллер для выполнения CRUD-операций
/// </summary>
/// <typeparam name="TDto">Тип модели для чтения</typeparam>
/// <typeparam name="TCreateDto">Тип модели для создания и обновления</typeparam>
/// <param name="service">Сервис для работы с сущностями</param>
/// <param name="getId">Функция получения идентификатора элемента</param>
public abstract class CrudControllerBase<TDto, TCreateDto>(
    ICrudService<TDto, TCreateDto> service,
    Func<TDto, int> getId) : ControllerBase
    where TDto : class
{
    /// <summary>
    /// Получить список всех элементов
    /// </summary>
    /// <returns>Коллекция элементов</returns>
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<TDto>>> GetAll()
    {
        return Ok(await service.GetAllAsync());
    }

    /// <summary>
    /// Получить элемент по идентификатору
    /// </summary>
    /// <param name="id">Идентификатор элемента</param>
    /// <returns>Найденный элемент</returns>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<TDto>> GetById(int id)
    {
        var result = await service.GetByIdAsync(id);
        if (result is null) return NotFound();

        return Ok(result);
    }

    /// <summary>
    /// Создать новый элемент
    /// </summary>
    /// <param name="dto">Данные для создания</param>
    /// <returns>Созданный элемент с присвоенным идентификатором</returns>
    [HttpPost]
    public async Task<ActionResult<TDto>> Create([FromBody] TCreateDto dto)
    {
        try
        {
            var result = await service.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = getId(result) },
                result);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is MySqlException { Number: 1452 })
        {
            return BadRequest("Связанная сущность не найдена");
        }
    }

    /// <summary>
    /// Обновить существующий элемент
    /// </summary>
    /// <param name="id">Идентификатор обновляемого элемента</param>
    /// <param name="dto">Новые данные элемента</param>
    /// <returns>Результат обновления элемента</returns>
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] TCreateDto dto)
    {
        try
        {
            var result = await service.UpdateAsync(id, dto);
            if (!result) return NotFound();

            return NoContent();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is MySqlException { Number: 1452 })
        {
            return BadRequest("Связанная сущность не найдена");
        }
    }

    /// <summary>
    /// Удалить элемент по идентификатору
    /// </summary>
    /// <param name="id">Идентификатор удаляемого элемента</param>
    /// <returns>Результат удаления элемента</returns>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var result = await service.DeleteAsync(id);
            if (!result) return NotFound();

            return NoContent();
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is MySqlException { Number: 1451 })
        {
            return Conflict("На удаляемую сущность ссылаются другие записи");
        }
    }
}