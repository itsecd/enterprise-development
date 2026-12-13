namespace AutoService.Contracts;

/// <summary>Карточка заказа на обслуживание.</summary>
/// <param name="Id">Идентификатор записи.</param>
/// <param name="CarId">Идентификатор автомобиля.</param>
/// <param name="ClientId">Идентификатор клиента.</param>
/// <param name="MechanicId">Идентификатор механика.</param>
/// <param name="WorkTypeIds">Идентификаторы видов работ.</param>
/// <param name="ReceiptDate">Дата и время приёма автомобиля.</param>
/// <param name="IssueDate">Дата и время выдачи, если автомобиль выдан.</param>
public sealed record OrderResponse(
    int Id, int CarId, int ClientId, int MechanicId, int[] WorkTypeIds, DateTimeOffset ReceiptDate, DateTimeOffset? IssueDate);
