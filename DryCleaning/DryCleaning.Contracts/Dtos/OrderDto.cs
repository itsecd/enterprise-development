using DryCleaning.Domain.Models;

namespace DryCleaning.Contracts.Dtos;

/// <summary>
/// DTO для отображения данных о заказе
/// </summary>
/// <param name="Id">Уникальный идентификатор заказа</param>
/// <param name="ClientId">Идентификатор клиента</param>
/// <param name="ClientName">ФИО клиента</param>
/// <param name="ItemId">Идентификатор изделия</param>
/// <param name="ItemName">Наименование изделия</param>
/// <param name="AcceptDate">Дата приема заказа</param>
/// <param name="ExeDays">Срок выполнения в днях</param>
/// <param name="Status">Текущий статус заказа</param>
public record OrderDto(
    int Id,
    int ClientId,
    string ClientName,
    int ItemId,
    string ItemName,
    DateTime AcceptDate,
    int ExeDays,
    Status Status);
