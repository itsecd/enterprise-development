namespace DryCleaning.Contracts.Dtos;

/// <summary>
/// DTO для отчета по топ-клиентам по количеству сданных изделий
/// </summary>
/// <param name="ClientId">Идентификатор клиента</param>
/// <param name="FullName">ФИО клиента</param>
/// <param name="ItemsCount">Количество сданных изделий</param>
public record TopClientDto(int ClientId, string FullName, int ItemsCount);
