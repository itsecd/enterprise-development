using Microsoft.AspNetCore.Mvc;
using Museum.Contracts.Dto;
using Museum.Contracts.Interfaces;

namespace Museum.Api.Controllers;

/// <summary>
/// Обрабатывает HTTP-запросы для работы с выставками
/// </summary>
[ApiController]
[Route("api/[controller]")]
public sealed class ExhibitionsController(
    IExhibitionService exhibitionService,
    ILogger<ExhibitionsController> logger) : ControllerBase
{
    /// <summary>
    /// Возвращает список всех выставок
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<ExhibitionDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ExhibitionDto>>> GetAll()
    {
        var exhibitions = await exhibitionService.GetAllAsync();
        return Ok(exhibitions);
    }

    /// <summary>
    /// Возвращает выставку по её идентификатору
    /// </summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ExhibitionDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ExhibitionDto>> GetById(int id)
    {
        var exhibition = await exhibitionService.GetByIdAsync(id);

        if (exhibition is null)
        {
            logger.LogWarning("Выставка {ExhibitionId} не найдена", id);
            return NotFound();
        }

        return Ok(exhibition);
    }

    /// <summary>
    /// Создаёт новую выставку
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ExhibitionDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ExhibitionDto>> Create(ExhibitionEditDto dto)
    {
        logger.LogInformation("Создание выставки {ExhibitionName}", dto.Name);

        var exhibition = await exhibitionService.CreateAsync(dto);


        return CreatedAtAction(
