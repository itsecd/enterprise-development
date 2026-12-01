using System.ComponentModel.DataAnnotations;

namespace DryCleaning.Contracts.Dto;

/// <summary>Данные для приёма нового заказа.</summary>
public class OrderCreateDto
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
}
