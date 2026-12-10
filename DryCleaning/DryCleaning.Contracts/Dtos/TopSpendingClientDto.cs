namespace DryCleaning.Contracts.Dtos;

/// <summary>
/// DTO для отчета по клиентам с наибольшей суммой затрат
/// </summary>
/// <param name="ClientId">Идентификатор клиента</param>
/// <param name="FullName">ФИО клиента</param>
/// <param name="TotalSpent">Общая сумма затрат клиента</param>
public record TopSpendingClientDto(int ClientId, string FullName, decimal TotalSpent);
