using DryCleaning.Domain.Data;
using DryCleaning.Domain.Models;

namespace DryCleaning.Infrastructure.Repositories;

/// <summary>
/// Реализация репозитория клиентов с хранением данных в памяти
/// </summary>
public class InMemoryClientRepository : IClientRepository
{
    private readonly List<Client> _clients = DataSeed.GetClients();

    /// <inheritdoc />
    public Task<IEnumerable<Client>> GetAllAsync(CancellationToken ct = default)
        => Task.FromResult<IEnumerable<Client>>(_clients);

    /// <inheritdoc />
    public Task<Client?> GetByIdAsync(int id, CancellationToken ct = default)
        => Task.FromResult(_clients.FirstOrDefault(c => c.Id == id));

    /// <inheritdoc />
    public Task AddAsync(Client entity, CancellationToken ct = default)
    {
        entity.Id = _clients.Count > 0 ? _clients.Max(c => c.Id) + 1 : 1;
        _clients.Add(entity);
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public Task UpdateAsync(Client entity, CancellationToken ct = default)
    {
        var index = _clients.FindIndex(c => c.Id == entity.Id);
        if (index != -1) _clients[index] = entity;
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var entity = _clients.FirstOrDefault(c => c.Id == id);
        if (entity != null) _clients.Remove(entity);
        return Task.CompletedTask;
    }
}
