using FoodDelivery.Application;
using Microsoft.AspNetCore.Mvc;

namespace FoodDelivery.Api;

/// <summary>
/// Обрабатывает ошибки при выполнении запросов.
/// </summary>
/// <param name="next">Следующий обработчик запроса.</param>
/// <param name="logger">Журнал приложения.</param>
public class ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
{
    /// <summary>
    /// Выполняет запрос <paramref name="context"/> и возвращает описание ошибки.
    /// </summary>
    /// <param name="context">Текущий HTTP-запрос.</param>
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception exception) when (exception is not OperationCanceledException || !context.RequestAborted.IsCancellationRequested)
        {
            if (context.Response.HasStarted) throw;

            var statusCode = exception switch
            {
                EntityNotFoundException => StatusCodes.Status404NotFound,
                EntityConflictException => StatusCodes.Status409Conflict,
                ArgumentException => StatusCodes.Status400BadRequest,
                _ => StatusCodes.Status500InternalServerError
            };
            if (statusCode == StatusCodes.Status500InternalServerError)
                logger.LogError(exception, "Ошибка при обработке запроса {Method} {Path}", context.Request.Method, context.Request.Path);
            else
                logger.LogWarning("Ошибка запроса {Method} {Path}: {Message}", context.Request.Method, context.Request.Path, exception.Message);

            var detail = statusCode == StatusCodes.Status500InternalServerError
                ? "Внутренняя ошибка сервера."
                : exception.Message;
            context.Response.StatusCode = statusCode;
            await context.Response.WriteAsJsonAsync(new ProblemDetails { Status = statusCode, Detail = detail });
        }
    }
}
