namespace DryCleaning.Contracts.Dtos;

/// <summary>
/// Статус выполнения заказа для передачи через API
/// </summary>
public enum OrderStatusDto
{
    /// <summary>
    /// Заказ принят от клиента
    /// </summary>
    Accept = 0,

    /// <summary>
    /// Заказ находится в обработке
    /// </summary>
    InProgress = 1,

    /// <summary>
    /// Обработка заказа завершена
    /// </summary>
    Completed = 2,

    /// <summary>
    /// Заказ выдан клиенту
    /// </summary>
    Given = 3
}
