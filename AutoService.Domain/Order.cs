namespace AutoService.Domain;

/// <summary>Заказ на обслуживание автомобиля клиента.</summary>
public class Order
{
    private List<WorkType> _workTypes = [];

    /// <summary>Уникальный идентификатор заказа.</summary>
    public required int Id { get; init; }

    /// <summary>Автомобиль, принятый на обслуживание.</summary>
    public required Car Car { get; set; }

    /// <summary>Клиент, оформивший заказ.</summary>
    public required Client Client { get; set; }

    /// <summary>Механик, ответственный за заказ.</summary>
    public required Mechanic Mechanic { get; set; }

    /// <summary>Виды работ, включённые в заказ.</summary>
    public IReadOnlyList<WorkType> WorkTypes
    {
        get => _workTypes;
        set => _workTypes = [.. value];
    }

    /// <summary>Дата и время приёма автомобиля.</summary>
    public required DateTime ReceiptDate { get; set; }

    /// <summary>Дата и время выдачи автомобиля, если выдача уже состоялась.</summary>
    public DateTime? IssueDate { get; set; }
}
