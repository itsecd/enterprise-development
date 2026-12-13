using AutoService.Contracts;

namespace AutoService.Application;

/// <summary>Операции с автомобилями.</summary>
public interface ICarService : ICrudService<CreateCarInput, UpdateCarInput, CarResponse>
{
    /// <summary>Возвращает автомобили указанного клиента.</summary>
    public Task<IReadOnlyList<CarResponse>> ListByClientAsync(int clientId, CancellationToken cancellationToken);
}
