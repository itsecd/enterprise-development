using BeautySalon.Contracts.Interfaces;

namespace BeautySalon.Contracts.Dto;

/// <summary>
/// Запись на приём (для чтения)
/// </summary>
/// <param name="Id">Уникальный идентификатор</param>
/// <param name="Client">Клиент, записавшийся на приём</param>
/// <param name="Master">Мастер, выполняющий услугу</param>
/// <param name="Service">Услуга</param>
/// <param name="DateTime">Дата и время приёма</param>
/// <param name="IsRegularClient">Признак постоянного клиента</param>
public record AppointmentDto(
    int Id,
    ClientDto Client,
    MasterDto Master,
    ServiceDto Service,
    DateTime DateTime,
    bool IsRegularClient) : IHasId;
