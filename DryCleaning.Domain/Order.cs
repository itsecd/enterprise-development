using DryCleaning.Domain.Enum;

namespace DryCleaning.Domain;

/// <summary>
/// Заказ
/// </summary>
public class Order
{
    /// <summary>Идентификатор клиента.</summary>
    public int ClientId { get; set; }

    /// <summary>Идентификатор изделия.</summary>
    public int ItemId { get; set; }

    /// <summary>Идентификатор заказа.</summary>
    public int Id { get; set; }
    /// <summary>Клиент, оформивший заказ.</summary>
    public required Client Client { get; set; }
    /// <summary>Изделие, принятое в чистку.</summary>
    public required Item Item { get; set; }
    /// <summary>Дата приёма заказа.</summary>
    public required DateTime AcceptDate { get; set; }
    /// <summary>Плановый срок обработки в днях.</summary>
    public required int ProcessingDays { get; set; }
    /// <summary>Текущий статус заказа.</summary>
    public required OrderStatus Status { get; set; }
    /// <summary>Дата завершения заказа, если он завершён.</summary>
    public DateTime? CompletedDate { get; set; }
}
