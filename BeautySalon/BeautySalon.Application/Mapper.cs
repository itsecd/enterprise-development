using BeautySalon.Domain.Entities;
using BeautySalon.Application.Contracts.Clients;
using BeautySalon.Application.Contracts.Masters;
using BeautySalon.Application.Contracts.Services;
using BeautySalon.Application.Contracts.Appointments;
using BeautySalon.Application.Contracts.Analytics;

namespace BeautySalon.Application;

/// <summary>
/// Маппер сущностей в Dto и обратно
/// </summary>
public static class Mapper
{
    /// <summary>
    /// Маппит сущность клиента в Dto для get запросов
    /// </summary>
    /// <param name="entity">Сущность клиента</param>
    /// <returns>Dto</returns>
    public static ClientDto Map(Client entity) => new(entity.Id, entity.FullName, entity.Gender, entity.Birthday, entity.PhoneNumber);

    /// <summary>
    /// Маппит Dto для put/post запросов в сущность клиента
    /// </summary>
    /// <param name="dto">Dto</param>
    /// <returns>Сущность клиента</returns>
    public static Client Map(ClientCreateUpdateDto dto) =>
        new() { Id = 0, FullName = dto.FullName, Gender = dto.Gender, Birthday = dto.Birthday, PhoneNumber = dto.PhoneNumber };

    /// <summary>
    /// Маппит список сущностей клиентов в список Dto для get запросов
    /// </summary>
    /// <param name="entities">Сущности клиентов</param>
    /// <returns>Список Dto</returns>
    public static IList<ClientDto> Map(IList<Client> entities) => [.. entities.Select(Map)];

    /// <summary>
    /// Маппит сущность мастера в Dto для get запросов
    /// </summary>
    /// <param name="entity">Сущность мастера</param>
    /// <returns>Dto</returns>
    public static MasterDto Map(Master entity) =>
        new(entity.Id, entity.FullName, entity.Gender, entity.PassportNumber, entity.Specialization, entity.WorkExperience);

    /// <summary>
    /// Маппит Dto для put/post запросов в сущность мастера
    /// </summary>
    /// <param name="dto">Dto</param>
    /// <returns>Сущность мастера</returns>
    public static Master Map(MasterCreateUpdateDto dto) =>
        new() { Id = 0, FullName = dto.FullName, Gender = dto.Gender, PassportNumber = dto.PassportNumber, Specialization = dto.Specialization, WorkExperience = dto.WorkExperience};

    /// <summary>
    /// Маппит список сущностей мастеров в список Dto для get запросов
    /// </summary>
    /// <param name="entities">Сущности мастеров</param>
    /// <returns>Список Dto</returns>
    public static IList<MasterDto> Map(IList<Master> entities) => [.. entities.Select(Map)];

    /// <summary>
    /// Маппит сущность услуги в Dto для get запросов
    /// </summary>
    /// <param name="entity">Сущность услуги</param>
    /// <returns>Dto</returns>
    public static ServiceDto Map(Service entity) =>
        new(entity.Id, entity.Name, entity.Category, entity.Price, entity.Duration);

    /// <summary>
    /// Маппит Dto для put/post запросов в сущность услуги
    /// </summary>
    /// <param name="dto">Dto</param>
    /// <returns>Сущность услуги</returns>
    public static Service Map(ServiceCreateUpdateDto dto) =>
        new() { Id = 0, Name = dto.Name, Category = dto.Category, Price = dto.Price, Duration = dto.Duration };

    /// <summary>
    /// Маппит список сущностей услуг в список Dto для get запросов
    /// </summary>
    /// <param name="entities">Сущности услуг</param>
    /// <returns>Список Dto</returns>
    public static IList<ServiceDto> Map(IList<Service> entities) => [.. entities.Select(entity => Map(entity))];

    /// <summary>
    /// Маппит сущность записи в Dto для get запросов
    /// </summary>
    /// <param name="entity">Сущность записи</param>
    /// <returns>Dto</returns>
    public static AppointmentDto Map(Appointment entity) =>
        new(entity.Id, Map(entity.Client), Map(entity.Service), Map(entity.Master), entity.StartTime, entity.IsRegular);

    /// <summary>
    /// Маппит Dto для put/post запросов в сущность записи
    /// </summary>
    /// <param name="dto">Dto</param>
    /// <param name="client">Сущность клиента</param>
    /// <param name="service">Сущность услуги</param>
    /// <param name="master">Сущность мастера</param>
    /// <returns>Сущность записи</returns>
    public static Appointment Map(AppointmentCreateUpdateDto dto, Client client, Service service, Master master) =>
        new() { Id = 0, Client = client, Service = service, Master = master, StartTime = dto.StartTime, IsRegular = dto.IsRegular };

    /// <summary>
    /// Маппит список сущностей записи в список Dto для get запросов
    /// </summary>
    /// <param name="entities">Список записей</param>
    /// <returns>Список Dto</returns>
    public static IList<AppointmentDto> Map(IList<Appointment> entities) => [.. entities.Select(Map)];

    /// <summary>
    /// Маппит сущность услуги и количество записей в Dto для аналитического запроса популярных услуг
    /// </summary>
    /// <param name="service">Сущность услуги</param>
    /// <param name="appointmentsCount">Количество записей</param>
    /// <returns>Dto</returns>
    public static PopularServiceDto Map(Service service, int appointmentsCount) => new(Mapper.Map(service), appointmentsCount);
}
