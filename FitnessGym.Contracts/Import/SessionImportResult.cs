namespace FitnessGym.Contracts.Import;

/// <summary>
/// Итог импорта пакета записей на занятия
/// </summary>
/// <param name="ImportedCount">Количество сохранённых записей</param>
/// <param name="RejectedCount">Количество отклонённых записей</param>
public record SessionImportResult(int ImportedCount, int RejectedCount);
