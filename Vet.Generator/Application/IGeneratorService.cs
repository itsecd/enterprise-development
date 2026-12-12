using Vet.Contracts.Dtos;

namespace Vet.Generator.Application;

/// <summary>
/// Сервис генерации пакетов записей на приём
/// </summary>
public interface IGeneratorService
{
    /// <summary>
    /// Формирует пакет контрактов записей на приём
    /// </summary>
    /// <returns>Список сгенерированных контрактов</returns>
    public IReadOnlyList<AppointmentCreateUpdateDto> GenerateBatch();
}
