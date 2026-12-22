namespace FoodDelivery.Wasm.Api;

/// <summary>
/// Формирует сообщение для пользователя по ответу API
/// </summary>
internal static class ApiError
{
    /// <summary>
    /// Возвращает описание ошибки запроса
    /// </summary>
    /// <param name="exception">Ошибка HTTP-запроса</param>
    /// <returns>Сообщение для интерфейса</returns>
    public static string Describe(Exception exception)
    {
        return exception switch
        {
            ApiException<ProblemDetails> { Result.Detail: { Length: > 0 } detail } => detail,
            ApiException { StatusCode: 400 } => "Проверьте значения полей.",
            ApiException { StatusCode: 404 } => "Запись не найдена.",
            ApiException { StatusCode: 409 } => "Операция конфликтует с существующими данными.",
            ApiException { StatusCode: 422 } => "Проверьте связанные записи.",
            HttpRequestException => "Не удалось подключиться к API.",
            _ => "Не удалось выполнить запрос."
        };
    }
}
