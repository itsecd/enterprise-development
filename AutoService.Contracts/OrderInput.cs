using System.ComponentModel.DataAnnotations;

namespace AutoService.Contracts;

/// <summary>Данные заказа на обслуживание.</summary>
public sealed record OrderInput
{
    /// <summary>Идентификатор автомобиля.</summary>
    [Range(1, int.MaxValue)]
    public int CarId { get; init; }

    /// <summary>Идентификатор клиента.</summary>
    [Range(1, int.MaxValue)]
    public int ClientId { get; init; }

    /// <summary>Идентификатор механика.</summary>
    [Range(1, int.MaxValue)]
    public int MechanicId { get; init; }

    /// <summary>Идентификаторы видов работ.</summary>
    [Required, MinLength(1)]
    public required int[] WorkTypeIds { get; init; }

    /// <summary>Дата и время приёма автомобиля.</summary>
    public required DateTimeOffset ReceiptDate { get; init; }

    /// <summary>Дата и время выдачи, если автомобиль выдан.</summary>
    public DateTimeOffset? IssueDate { get; init; }
}
