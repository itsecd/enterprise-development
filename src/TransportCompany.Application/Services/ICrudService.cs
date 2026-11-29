using TransportCompany.Application.Contracts;

namespace TransportCompany.Application.Services;

/// <summary>
/// Определяет общие CRUD-операции для сервисов приложения
/// </summary>
public interface ICrudService<TRequest, TResponse>
    where TResponse : IEntityResponse
{
    /// <summary>
    /// Возвращает все сущности
    /// </summary>
    public IReadOnlyList<TResponse> GetAll();

    /// <summary>
    /// Возвращает сущность по идентификатору
    /// </summary>
    public TResponse? GetById(int id);

    /// <summary>
    /// Создаёт новую сущность
    /// </summary>
    /// <exception cref="Exceptions.ReferenceNotFoundException">Связанная сущность не найдена</exception>
    /// <exception cref="Exceptions.BusinessValidationException">Нарушены правила валидации</exception>
    /// <exception cref="Exceptions.ConflictException">Конфликт уникальности или состояния</exception>
    public TResponse Add(TRequest request);

    /// <summary>
    /// Обновляет существующую сущность
    /// </summary>
    /// <exception cref="Exceptions.ReferenceNotFoundException">Связанная сущность не найдена</exception>
    /// <exception cref="Exceptions.BusinessValidationException">Нарушены правила валидации</exception>
    /// <exception cref="Exceptions.ConflictException">Конфликт уникальности или состояния</exception>
    public bool Update(int id, TRequest request);

    /// <summary>
    /// Удаляет сущность по идентификатору
    /// </summary>
    /// <exception cref="Exceptions.ConflictException">Сущность используется в связанных записях</exception>
    public bool Delete(int id);
}