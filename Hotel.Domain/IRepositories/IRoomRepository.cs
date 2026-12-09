using Hotel.Domain.Entities;

namespace Hotel.Domain.IRepositories;

/// <summary>
/// Наследник базового репозитория для номеров
/// </summary>
public interface IRoomRepository : IRepository<Room, int> { }