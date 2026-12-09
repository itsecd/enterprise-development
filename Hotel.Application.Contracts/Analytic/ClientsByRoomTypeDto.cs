using Hotel.Application.Contracts.Client;
using Hotel.Domain.Shared.Enums;

namespace Hotel.Application.Contracts.Analytic;

/// <summary>
/// DTO категории номеров и их клиентов
/// </summary>
/// <param name="Category">Категория номеров</param>
/// <param name="Clients">Клиенты</param>
public record ClientsByRoomTypeDto(
    RoomCategory Category,
    IEnumerable<ClientResponseDto> Clients
);