using System.ComponentModel.DataAnnotations;
using BeautySalon.Contracts.Interfaces;
using BeautySalon.Contracts.Customers;
using BeautySalon.Contracts.Appointments;
using Microsoft.AspNetCore.Mvc;

namespace BeautySalon.Api.Controllers;

/// <summary>
/// HTTP операции для ресурса customers
/// </summary>
/// <param name="service">Сервис приложения</param>
/// <param name="appointments">Сервис записей</param>
[ApiController]
[Route("api/customers")]
[Produces("application/json")]
public sealed class CustomersController(
    ICustomerService service, IAppointmentService appointments) : CrudController<SaveCustomerRequest, CustomerResponse>(service)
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
        return Ok(await appointments.GetByCustomerAsync(id, cancellationToken));
    }
}
