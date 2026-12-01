using Microsoft.Extensions.Options;
using Vet.Contracts.Dtos;
using Vet.Generator.Domain;

namespace Vet.Generator.Application;

/// <summary>
/// Реализация сервиса генерации пакетов записей
/// </summary>
/// <param name="appointmentFactory">Фабрика записей на приём</param>
/// <param name="options">Настройки генератора</param>
public sealed class GeneratorService(
    IAppointmentFactory appointmentFactory,
    IOptions<GeneratorOptions> options) : IGeneratorService
{
    /// <summary>
    /// Формирует пакет контрактов записей на приём
    /// </summary>
    /// <returns>Список сгенерированных контрактов</returns>
    public IReadOnlyList<AppointmentCreateUpdateDto> GenerateBatch() =>
        Enumerable.Range(0, options.Value.BatchSize)
            .Select(_ => appointmentFactory.Create())
            .ToList();
}
