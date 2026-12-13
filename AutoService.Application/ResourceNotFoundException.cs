namespace AutoService.Application;

/// <summary>Запрошенная запись отсутствует.</summary>
/// <param name="resource">Название запрошенной сущности.</param>
/// <param name="id">Идентификатор записи.</param>
public sealed class ResourceNotFoundException(string resource, int id) : Exception($"{resource} {id} was not found.");
