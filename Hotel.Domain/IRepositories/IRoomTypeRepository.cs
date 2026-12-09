using Hotel.Domain.Entities;

namespace Hotel.Domain.IRepositories;

/// <summary>
/// Наследник базового репозитория для типов номеров
/// </summary>
public interface IRoomTypeRepository : IRepository<RoomType, int> { }