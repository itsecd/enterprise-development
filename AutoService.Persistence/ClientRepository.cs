using AutoService.Domain;

namespace AutoService.Persistence;

internal sealed class ClientRepository(AutoServiceDbContext db) : EfRepository<Client>(db), IClientRepository;
