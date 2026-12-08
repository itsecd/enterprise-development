using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TransportCompany.Application.Exceptions;

namespace TransportCompany.Server.ExceptionHandlers;

/// <summary>
/// Преобразует исключения прикладного уровня в стандартизированные ответы ProblemDetails
/// </summary>
public class ApplicationExceptionHandler(
    IProblemDetailsService problemDetailsService,
    ILogger<ApplicationExceptionHandler> logger) : IExceptionHandler
{
    /// <inheritdoc />
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var error = exception switch
        {
            ReferenceNotFoundException => (Status: StatusCodes.Status422UnprocessableEntity, Title: "Связанная сущность не найдена"),
            BusinessValidationException => (Status: StatusCodes.Status400BadRequest, Title: "Нарушение бизнес-правил"),
            ConflictException => (Status: StatusCodes.Status409Conflict, Title: "Конфликт данных"),
            _ => default
        };

        if (error == default)
        {
            return false;
        }

        logger.LogWarning("Запрос отклонён ({StatusCode}): {Message}", error.Status, exception.Message);

        httpContext.Response.StatusCode = error.Status;

        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = new ProblemDetails
            {
                Status = error.Status,
                Title = error.Title,
                Detail = exception.Message
            }
        });
    }
}