using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Diagnostics;
using Npgsql;

namespace FitnessClub.Api;

/// <summary>
/// Журналирует ошибки API и формирует безопасный ответ для клиента.
/// </summary>
/// <param name="logger">Журнал ошибок при обработке запросов.</param>
public sealed class ApiExceptionHandler(ILogger<ApiExceptionHandler> logger) : IExceptionHandler
{
    /// <inheritdoc />
    public async ValueTask<bool> TryHandleAsync(
        HttpContext context, Exception exception, CancellationToken cancellationToken)
    {
        var (status, message) = exception.GetBaseException() switch
        {
            PostgresException { SqlState: PostgresErrorCodes.UniqueViolation } =>
                (409, "Запись с такими уникальными данными уже существует."),
            PostgresException { SqlState: PostgresErrorCodes.ForeignKeyViolation or PostgresErrorCodes.RestrictViolation } =>
                (409, "Операция невозможна из-за связанных записей."),
            ValidationException error => (400, error.Message),
            _ => (500, "Не удалось выполнить запрос.")
        };

        if (status == 500)
        {
            logger.LogError(exception, "Ошибка обработки запроса {Method} {Path}",
                context.Request.Method, context.Request.Path);
        }
        else
        {
            logger.LogWarning("Запрос {Method} {Path} отклонён с кодом {Status}",
                context.Request.Method, context.Request.Path, status);
        }

        await Results.Problem(statusCode: status, title: message).ExecuteAsync(context);
        return true;
    }
}
