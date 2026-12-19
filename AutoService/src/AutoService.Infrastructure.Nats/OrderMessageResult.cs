namespace AutoService.Infrastructure.Nats;

/// <summary>
/// Итог обработки сообщения с заказом
/// </summary>
public enum OrderMessageResult
{
    /// <summary>
    /// Заказ сохранён
    /// </summary>
    Saved,

    /// <summary>
    /// Заказ отклонён: сообщение не разобрано или данные нарушают проверки и правила автосервиса.
    /// Повторная доставка не поможет
    /// </summary>
    Rejected
}
