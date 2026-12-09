using Hotel.Domain.Entities;
using Hotel.Domain.IRepositories;

namespace Hotel.Infrastructure.Repositories;

public class RoomTypeRepository(HotelDbContext context) :
    EfRepository<RoomType, int>(context), IRoomTypeRepository
{ }