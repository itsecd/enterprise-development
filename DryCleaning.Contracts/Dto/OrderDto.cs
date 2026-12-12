using DryCleaning.Domain.Enum;

namespace DryCleaning.Contracts.Dto;

/// <summary>Карточка заказа.</summary>
public class OrderDto
{
    /// <summary>Идентификатор заказа.</summary>
    public required int Id { get; set; }
    /// <summary>Клиент, оформивший заказ.</summary>
    public required ClientDto Client { get; set; }
    /// <summary>Изделие, принятое в чистку.</summary>
    public required ItemDto Item { get; set; }
    /// <summary>Текущий статус заказа.</summary>
    public required OrderStatus Status { get; set; }
    /// <summary>Плановый срок обработки в днях.</summary>
    public int ProcessingDays { get; set; }
    /// <summary>Дата приёма заказа.</summary>
    public required DateTime AcceptDate { get; set; }
    /// <summary>Дата завершения заказа, если он завершён.</summary>
    public DateTime? CompletedDate { get; set; }
}
