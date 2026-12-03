using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace FoodDelivery.Api.Middleware;

/// <summary>
/// Обработчик исключений Web API, формирующий стандартизированные ответы <see cref="ProblemDetails"/>.
/// </summary>
/// <param name="problemDetailsService">Сервис сериализации ответов ProblemDetails.</param>
public class ApiExceptionHandler(IProblemDetailsService problemDetailsService) : IExceptionHandler
{
    /// <inheritdoc />
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var problem = MapToProblemDetails(httpContext, exception);
        if (problem is null)
        {
            return false;
        }

        httpContext.Response.StatusCode = problem.Status!.Value;

        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = problem,
            Exception = exception
        });
    }

    private static ProblemDetails? MapToProblemDetails(HttpContext context, Exception exception)
    {
        return exception switch
        {
            KeyNotFoundException notFound => CreateProblem(
                StatusCodes.Status404NotFound,
                "Объект не найден",
                notFound.Message,
                context.Request.Path),
            ArgumentException badArgument => CreateProblem(
                StatusCodes.Status400BadRequest,
                "Ошибка валидации аргументов",
                badArgument.Message,
                context.Request.Path),
            InvalidOperationException conflict => CreateProblem(
                StatusCodes.Status409Conflict,
                "Нарушение целостности или состояния ресурса",
                conflict.Message,
                context.Request.Path),
            _ => null
        };
    }

    private static ProblemDetails CreateProblem(int statusCode, string title, string detail, string instance)
    {
        return new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = detail,
            Instance = instance
        };
    }
}
