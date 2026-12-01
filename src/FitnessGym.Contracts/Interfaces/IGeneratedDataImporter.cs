using FitnessGym.Contracts.Generation;

namespace FitnessGym.Contracts.Interfaces;

/// <summary>
/// Атомарное сохранение пакета. Повторно полученный MessageId не создаёт записи.
/// </summary>
public interface IGeneratedDataImporter
{
    public Task<bool> ImportAsync(GeneratedDataBatch batch, CancellationToken cancellationToken = default);
}
