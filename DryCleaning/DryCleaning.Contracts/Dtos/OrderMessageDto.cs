namespace DryCleaning.Contracts.Dtos;

/// <summary>
/// DTO для передачи данных о новом заказе через брокер сообщений (RabbitMQ)
/// </summary>
/// <param name="ClientId">Идентификатор клиента</param>
/// <param name="ClientName">ФИО клиента</param>
/// <param name="ClientPhoneNumber">Номер телефона клиента</param>
/// <param name="ItemId">Идентификатор изделия</param>
/// <param name="ItemName">Наименование изделия</param>
/// <param name="AcceptDate">Дата приема заказа</param>
/// <param name="ExeDays">Срок выполнения в днях</param>
/// <param name="Status">Текущий статус заказа (0 - Accept, 1 - InProgress, 2 - Completed, 3 - Given)</param>
public record OrderMessageDto(
    int ClientId,
    string ClientName,
    string ClientPhoneNumber,
    int ItemId,
    string ItemName,
    DateTime AcceptDate,
    int ExeDays,
    int Status);
