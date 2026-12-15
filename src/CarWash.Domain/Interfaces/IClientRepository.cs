using CarWash.Domain.Entities;

namespace CarWash.Domain.Interfaces;

/// <summary>
/// Репозиторий клиентов
/// </summary>
public interface IClientRepository : IRepository<Client>
{
    /// <summary>
    /// Ищет клиента по ФИО и телефону
    /// </summary>
    /// <param name="fullName">ФИО клиента</param>
    /// <param name="phone">Номер телефона (может отсутствовать)</param>
    /// <returns>Клиент или null, если не найден</returns>
    public Task<Client?> FindByFullNameAndPhoneAsync(string fullName, string? phone);
}
