using EnterpriseDevelopment.Domain.Entities;

namespace EnterpriseDevelopment.Application.Repositories;

/// <summary>
/// Интерфейс репозитория клиентов
/// </summary>
public interface IClientRepository : IAsyncRepository<Client>
{
}
