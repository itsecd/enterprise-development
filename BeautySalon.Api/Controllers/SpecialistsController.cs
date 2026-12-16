using System.ComponentModel.DataAnnotations;
using BeautySalon.Contracts.Interfaces;
using BeautySalon.Contracts.Specialists;
using BeautySalon.Contracts.Appointments;
using Microsoft.AspNetCore.Mvc;

namespace BeautySalon.Api.Controllers;

/// <summary>
/// HTTP операции для ресурса specialists
/// </summary>
/// <param name="service">Сервис приложения</param>
/// <param name="appointments">Сервис записей</param>
[ApiController]
[Route("api/specialists")]
[Produces("application/json")]
public sealed class SpecialistsController(
    ISpecialistService service, IAppointmentService appointments) : CrudController<SaveSpecialistRequest, SpecialistResponse>(service)
{
    /// <summary>
    /// Получить связанные записи
    /// </summary>
    /// <param name="id">Идентификатор объекта</param>
    /// <param name="cancellationToken">Токен отмены запроса</param>
    [HttpGet("{id:int}/appointments")]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(IReadOnlyList<AppointmentResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<AppointmentResponse>>> GetAppointments([Range(1, int.MaxValue)] int id, CancellationToken cancellationToken)
    {
        return Ok(await appointments.GetBySpecialistAsync(id, cancellationToken));
    }
}
