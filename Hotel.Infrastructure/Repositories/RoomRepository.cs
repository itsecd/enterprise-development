using Hotel.Domain.Entities;
using Hotel.Domain.IRepositories;

namespace Hotel.Infrastructure.Repositories;

public class RoomRepository(HotelDbContext context) :
    EfRepository<Room, int>(context), IRoomRepository
{ }