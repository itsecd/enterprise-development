using AutoService.Application;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace AutoService.Api.Infrastructure;

internal sealed class ApiExceptionHandler(ILogger<ApiExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext context, Exception exception, CancellationToken cancellationToken)
    {
        var result = exception switch
        {
            InputValidationException failure => Results.ValidationProblem(
                failure.Errors.ToDictionary(error => error.Key, error => error.Value)),
            ResourceNotFoundException => Results.Problem(detail: exception.Message, statusCode: StatusCodes.Status404NotFound),
            ResourceConflictException => Results.Problem(detail: exception.Message, statusCode: StatusCodes.Status409Conflict),
            _ => Results.Problem(statusCode: StatusCodes.Status500InternalServerError)
        };

        if (exception is not (InputValidationException or ResourceNotFoundException or ResourceConflictException))
        {
            logger.LogError(exception, "Unhandled API error. TraceId: {TraceId}", context.TraceIdentifier);
        }

        await result.ExecuteAsync(context);

        return true;
    }
}
