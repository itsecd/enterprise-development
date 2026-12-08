using FitnessGym.Contracts.Dtos;
using FitnessGym.Contracts.Import;

namespace FitnessGym.Contracts.Interfaces;

/// <summary>
/// Сервис импорта сгенерированных записей на занятия
/// </summary>
public interface ISessionImportService
{
    /// <summary>
    /// Получить справочные данные для генерации контрактов
    /// </summary>
    public Task<TrainingReferences> GetReferencesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Проверить и сохранить пакет записей на занятия
    /// </summary>
    /// <param name="sessions">Пакет записей</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns>Количество сохранённых и отклонённых записей.</returns>
    public Task<SessionImportResult> ImportAsync(
        IReadOnlyCollection<TrainingSessionEditDto> sessions,
        CancellationToken cancellationToken = default);
}
