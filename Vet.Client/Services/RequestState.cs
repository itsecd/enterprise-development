using System.Text.Json;

namespace Vet.Client.Services;

/// <summary>Состояние запроса в интерфейсе</summary>
internal sealed class RequestState
{
    /// <summary>Признак выполнения запроса</summary>
    public bool IsBusy { get; private set; }

    /// <summary>Текст ошибки последнего запроса</summary>
    public string? Error { get; private set; }

    /// <summary>Выполняет запрос и сохраняет сообщение об ошибке</summary>
    /// <param name="action">Операция клиента</param>
    /// <param name="logger">Логгер страницы</param>
    /// <returns>Признак успешного завершения</returns>
    public async Task<bool> RunAsync(Func<Task> action, ILogger logger)
    {
        if (IsBusy)
        {
            return false;
        }

        IsBusy = true;
        Error = null;
        try
        {
            await action();
            return true;
        }
        catch (HttpRequestException exception)
        {
            logger.LogWarning(exception, "Ошибка запроса к Vet API");
            Error = exception.StatusCode.HasValue ? exception.Message : "Не удалось подключиться к Vet API";
        }
        catch (JsonException exception)
        {
            logger.LogWarning(exception, "Не удалось прочитать ответ Vet API");
            Error = "Vet API вернул ответ в неожиданном формате";
        }
        catch (OperationCanceledException exception)
        {
            logger.LogWarning(exception, "Запрос к Vet API отменён");
            Error = "Vet API не ответил вовремя";
        }
        finally
        {
            IsBusy = false;
        }

        return false;
    }
}
