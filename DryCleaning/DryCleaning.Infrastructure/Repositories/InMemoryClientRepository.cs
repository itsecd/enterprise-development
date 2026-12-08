using DryCleaning.Domain.Data;
using DryCleaning.Domain.Models;

namespace DryCleaning.Infrastructure.Repositories;

/// <summary>
/// Реализация репозитория клиентов с хранением данных в памяти
/// </summary>
public class InMemoryClientRepository : IClientRepository
{
    private readonly List<Client> _clients = DataSeed.GetClients();

    public IEnumerable<Client> GetAll() => _clients;

    public Client? GetById(int id) => _clients.FirstOrDefault(c => c.Id == id);

    public void Add(Client entity)
    {
        entity.Id = _clients.Any() ? _clients.Max(c => c.Id) + 1 : 1;
        _clients.Add(entity);
    }

    public void Update(Client entity)
    {
        var index = _clients.FindIndex(c => c.Id == entity.Id);
        if (index != -1) _clients[index] = entity;
    }

    public void Delete(int id)
    {
        var entity = GetById(id);
        if (entity != null) _clients.Remove(entity);
    }
}

