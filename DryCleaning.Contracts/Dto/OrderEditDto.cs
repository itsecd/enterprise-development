using System.ComponentModel.DataAnnotations;
using DryCleaning.Domain.Enum;

namespace DryCleaning.Contracts.Dto;

/// <summary>Данные для изменения заказа.</summary>
public class OrderEditDto
{
    /// <summary>Идентификатор клиента.</summary>
    [Required, Range(1, int.MaxValue)]
    public required int ClientId { get; set; }

    /// <summary>Идентификатор изделия.</summary>
    [Required, Range(1, int.MaxValue)]
    public required int ItemId { get; set; }

    /// <summary>Плановый срок обработки в днях.</summary>
    [Required, Range(1, int.MaxValue)]
    public required int ProcessingDays { get; set; }

    /// <summary>Текущий статус заказа.</summary>
    [Required, EnumDataType(typeof(OrderStatus))]
    public required OrderStatus Status { get; set; }

    /// <summary>Дата завершения заказа, если он завершён.</summary>
    public DateTime? CompletedDate { get; set; }
}
