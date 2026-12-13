using AutoService.Domain;

namespace AutoService.Persistence;

internal sealed class MechanicRepository(AutoServiceDbContext db) : EfRepository<Mechanic>(db), IMechanicRepository;
