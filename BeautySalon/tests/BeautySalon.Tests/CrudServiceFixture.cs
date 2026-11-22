using BeautySalon.Application.Services;
using BeautySalon.Infrastructure.InMemory;

namespace BeautySalon.Tests;

/// <summary>
/// Фикстура для тестов CRUD-сервисов поверх in-memory репозиториев.
/// Тесты изменяют данные, поэтому каждый сервис собирается на отдельном хранилище.
/// </summary>
public class CrudServiceFixture
{
    /// <summary>
    /// Создаёт сервис клиентов на новом хранилище
    /// </summary>
    /// <returns>Сервис клиентов, репозитории которого смотрят в одно изолированное хранилище</returns>
    public ClientService CreateClientService()
    {
        var store = new BeautySalonDataStore();
        return new ClientService(new ClientRepository(store), new AppointmentRepository(store));
    }

    /// <summary>
    /// Создаёт сервис мастеров на новом хранилище
    /// </summary>
    /// <returns>Сервис мастеров, репозитории которого смотрят в одно изолированное хранилище</returns>
    public MasterService CreateMasterService()
    {
        var store = new BeautySalonDataStore();
        return new MasterService(new MasterRepository(store), new AppointmentRepository(store));
    }

    /// <summary>
    /// Создаёт сервис услуг на новом хранилище
    /// </summary>
    /// <returns>Сервис услуг, репозитории которого смотрят в одно изолированное хранилище</returns>
    public SalonServiceService CreateServiceService()
    {
        var store = new BeautySalonDataStore();
        return new SalonServiceService(new ServiceRepository(store), new AppointmentRepository(store));
    }

    /// <summary>
    /// Создаёт сервис записей на новом хранилище
    /// </summary>
    /// <returns>Сервис записей, репозитории которого смотрят в одно изолированное хранилище</returns>
    public AppointmentService CreateAppointmentService()
    {
        var store = new BeautySalonDataStore();
        return new AppointmentService(
            new AppointmentRepository(store),
            new ClientRepository(store),
            new MasterRepository(store),
            new ServiceRepository(store));
    }
}
