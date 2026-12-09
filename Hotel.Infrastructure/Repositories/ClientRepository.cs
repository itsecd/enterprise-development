using Hotel.Domain.Entities;
using Hotel.Domain.IRepositories;

namespace Hotel.Infrastructure.Repositories;

public class ClientRepository(HotelDbContext context) :
    EfRepository<Client, int>(context), IClientRepository
{ }