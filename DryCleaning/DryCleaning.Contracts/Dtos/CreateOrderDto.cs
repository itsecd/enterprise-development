using DryCleaning.Domain.Models;

namespace DryCleaning.Contracts.Dtos;

/// <summary>
/// DTO для создания нового заказа
/// </summary>
/// <param name="ClientId">Идентификатор клиента</param>
/// <param name="ItemId">Идентификатор изделия</param>
/// <param name="AcceptDate">Дата приема заказа</param>
/// <param name="ExeDays">Срок выполнения в днях</param>
/// <param name="Status">Начальный статус заказа</param>
public record CreateOrderDto(
    int ClientId,
    int ItemId,
    DateTime AcceptDate,
    int ExeDays,
    Status Status);
