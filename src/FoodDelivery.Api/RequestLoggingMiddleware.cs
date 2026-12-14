namespace FoodDelivery.Api;

/// <summary>
/// Записывает сведения об HTTP-запросах.
/// </summary>
/// <param name="next">Следующий обработчик запроса.</param>
/// <param name="logger">Журнал приложения.</param>
public class RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
{
    /// <summary>
    /// Выполняет запрос <paramref name="context"/> и записывает его результат.
    /// </summary>
    /// <param name="context">Текущий HTTP-запрос.</param>
    public async Task InvokeAsync(HttpContext context)
    {
        await next(context);
        logger.LogInformation("Запрос {Method} {Path}: {StatusCode}", context.Request.Method, context.Request.Path, context.Response.StatusCode);
    }
}
