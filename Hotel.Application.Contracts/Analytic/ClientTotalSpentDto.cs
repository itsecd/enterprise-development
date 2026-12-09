using Hotel.Application.Contracts.Client;

namespace Hotel.Application.Contracts.Analytic;

/// <summary>
/// DTO клиента и его суммарных трат на бронирования
/// </summary>
/// <param name="Client">Клиент</param>
/// <param name="TotalSpent">Сумма бронирований</param>
public record ClientTotalSpentDto(
    ClientResponseDto Client,
    double TotalSpent
);