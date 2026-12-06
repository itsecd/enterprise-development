namespace AutoServiceLab.Api.Services;

/// <summary>
/// Хранит состояние подписки на NATS и текущего запроса генерации заказов
/// </summary>
public class OrderGenerationSubscriptionState
{
    private readonly TaskCompletionSource _subscriptionReady =
        new(TaskCreationOptions.RunContinuationsAsynchronously);

    private readonly TaskCompletionSource _requestCompleted =
        new(TaskCreationOptions.RunContinuationsAsynchronously);

    private readonly Lock _lock = new();

    private Guid? _requestId;

    /// <summary>
    /// Устанавливает признак готовности подписки API
    /// </summary>
    public void SetSubscriptionReady()
    {
        _subscriptionReady.TrySetResult();
    }

    /// <summary>
    /// Ожидает готовности подписки API
    /// </summary>
    /// <param name="cancellationToken">Токен отмены ожидания</param>
    /// <returns>Задача, завершающаяся после готовности подписки</returns>
    public Task WaitUntilSubscriptionReadyAsync(
        CancellationToken cancellationToken)
    {
        return _subscriptionReady.Task.WaitAsync(cancellationToken);
    }

    /// <summary>
    /// Сохраняет идентификатор текущего запроса генерации
    /// </summary>
    /// <param name="requestId">Идентификатор запроса</param>
    public void SetRequestId(Guid requestId)
    {
        lock (_lock)
        {
            _requestId = requestId;
        }
    }

    /// <summary>
    /// Проверяет, соответствует ли идентификатор текущему запросу
    /// </summary>
    /// <param name="requestId">Проверяемый идентификатор запроса</param>
    /// <returns>true, если запрос является текущим</returns>
    public bool IsCurrentRequest(Guid requestId)
    {
        lock (_lock)
        {
            return _requestId == requestId;
        }
    }

    /// <summary>
    /// Устанавливает признак завершения обработки запроса
    /// </summary>
    public void CompleteRequest()
    {
        _requestCompleted.TrySetResult();
    }

    /// <summary>
    /// Устанавливает ошибку завершения обработки запроса
    /// </summary>
    /// <param name="exception">Ошибка, возникшая при обработке запроса</param>
    public void FailRequest(Exception exception)
    {
        _requestCompleted.TrySetException(exception);
    }

    /// <summary>
    /// Ожидает завершения обработки текущего запроса
    /// </summary>
    /// <param name="cancellationToken">Токен отмены ожидания</param>
    /// <returns>Задача, завершающаяся после обработки запроса</returns>
    public Task WaitUntilRequestCompletedAsync(
        CancellationToken cancellationToken)
    {
        return _requestCompleted.Task.WaitAsync(cancellationToken);
    }
}