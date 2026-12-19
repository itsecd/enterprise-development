namespace BeautySalon.Contracts.Dto;

/// <summary>
/// Клиент и мастера, к которым он записан (для аналитики)
/// </summary>
/// <param name="Client">Клиент</param>
/// <param name="Masters">Мастера, к которым клиент записан</param>
public record ClientWithMastersDto(ClientDto Client, IReadOnlyList<MasterDto> Masters);
