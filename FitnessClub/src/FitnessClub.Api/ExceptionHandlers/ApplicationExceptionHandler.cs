using FitnessClub.Application.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MySqlConnector;

namespace FitnessClub.Api.ExceptionHandlers;

/// <summary>
/// Превращает исключения приложения в HTTP-ответы
/// </summary>
public class ApplicationExceptionHandler(ILogger<ApplicationExceptionHandler> logger) : IExceptionHandler
{
    /// <summary>
    /// Обработать исключение и сформировать HTTP-ответ
    /// </summary>
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var (status, title, detail) = exception switch
        {
            NotFoundException notFound =>
                (StatusCodes.Status404NotFound, "Ресурс не найден", notFound.Message),
            ConflictException conflict =>
                (StatusCodes.Status409Conflict, "Конфликт данных", conflict.Message),
            DbUpdateException { InnerException: MySqlException { Number: 1062 } } =>
                (StatusCodes.Status409Conflict, "Конфликт данных", "Ресурс с такими данными уже существует."),
            _ => (0, string.Empty, string.Empty)
        };
        if (status == 0)
        {
            logger.LogError(exception, "Необработанная ошибка при обработке HTTP-запроса");
            return false;
        }
        httpContext.Response.StatusCode = status;
        await httpContext.Response.WriteAsJsonAsync(
            new ProblemDetails { Status = status, Title = title, Detail = detail },
            cancellationToken);
        return true;
    }
}