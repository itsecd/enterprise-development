namespace FitnessGym.Contracts.Import;

/// <summary>
/// Справочные данные, на которые ссылаются сгенерированные записи
/// </summary>
/// <param name="ClientIds">Идентификаторы существующих клиентов</param>
/// <param name="TrainerIds">Идентификаторы существующих тренеров</param>
/// <param name="Halls">Допустимые названия залов</param>
public record TrainingReferences(
    IReadOnlyList<int> ClientIds,
    IReadOnlyList<int> TrainerIds,
    IReadOnlyList<string> Halls);
