using Vet.Contracts.Dtos;

namespace Vet.Generator.Domain;

/// <summary>
/// Генератор контрактов записей на приём
/// </summary>
public interface IAppointmentFactory
{
    /// <summary>
    /// Создаёт контракт записи на приём
    /// </summary>
    /// <returns>Новый контракт записи на приём</returns>
    public AppointmentCreateUpdateDto Create();
}
