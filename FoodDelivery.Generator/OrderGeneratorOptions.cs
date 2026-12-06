namespace FoodDelivery.Generator;

/// <summary>
/// Параметры генерации заказов, передаваемые оркестратором
/// </summary>
public sealed class OrderGeneratorOptions
{
    /// <summary>
    /// Максимальное количество заказов в одной партии
    /// </summary>
    public int BatchSize { get; init; }

    /// <summary>
    /// Общее количество заказов, создаваемых за один запуск генератора
    /// </summary>
    public int PayloadLimit { get; init; }

    /// <summary>
    /// Пауза между отправкой партий в секундах.
    /// </summary>
    public int WaitTimeSeconds { get; init; }

    /// <summary>
    /// Верхняя граница диапазона идентификаторов клиентов.
    /// Генератор выбирает идентификатор от единицы до этого значения включительно
    /// </summary>
    public int MaxCustomerId { get; init; }

    /// <summary>
    /// Идентификатор ресторана, для которого создаются заказы
    /// </summary>
    public int RestaurantId { get; init; }

    /// <summary>
    /// Идентификаторы блюд ресторана, доступных для добавления в заказ
    /// </summary>
    public int[] DishIds { get; init; } = [];
}