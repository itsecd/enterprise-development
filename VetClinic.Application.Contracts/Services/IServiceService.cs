namespace VetClinic.Application.Contracts.Services;

/// <summary>
/// Интерфейс прикладного сервиса для управления перечнем медицинских услуг и тарифов клиники.
/// </summary>
public interface IServiceService : IApplicationService<ServiceDto, ServiceCreateUpdateDto, int>;
