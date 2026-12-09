using Hotel.Domain.Entities;

namespace Hotel.Domain.IRepositories;

/// <summary>
/// Наследник базового репозитория для клиентов
/// </summary>
public interface IClientRepository : IRepository<Client, int> { }