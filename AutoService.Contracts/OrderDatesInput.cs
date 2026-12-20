namespace AutoService.Contracts;

/// <summary>Даты приёма и выдачи автомобиля по заказу.</summary>
public sealed record OrderDatesInput
{
    /// <summary>Дата и время приёма автомобиля.</summary>
    public required DateTimeOffset ReceiptDate { get; init; }

    /// <summary>Дата и время выдачи. Пустое значение оставляет заказ открытым.</summary>
    public DateTimeOffset? IssueDate { get; init; }
}
