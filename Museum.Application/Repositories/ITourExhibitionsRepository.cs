using Museum.Contracts;

namespace Museum.Application.Repositories;

/// <summary>
/// Предоставляет операции с данными связей экскурсий и выставок.
/// </summary>
public interface ITourExhibitionsRepository
{
    /// <summary>
    /// Возвращает все записи.
    /// </summary>
    Task<IReadOnlyList<TourExhibitionResponse>> GetAllAsync();

    /// <summary>
    /// Возвращает запись по идентификатору.
    /// </summary>
    /// <param name="tourId">Идентификатор экскурсии.</param>
    /// <param name="exhibitionId">Идентификатор выставки.</param>
    Task<TourExhibitionResponse?> GetByIdAsync(int tourId, int exhibitionId);

    /// <summary>
    /// Создаёт запись.
    /// </summary>
    /// <param name="request">Данные запроса.</param>
    Task<(RepositoryChangeResult Status, TourExhibitionResponse? Response)> CreateAsync(TourExhibitionRequest request);

    /// <summary>
    /// Изменяет запись.
    /// </summary>
    /// <param name="tourId">Идентификатор экскурсии.</param>
    /// <param name="exhibitionId">Идентификатор выставки.</param>
    /// <param name="request">Данные запроса.</param>
    Task<RepositoryChangeResult> UpdateAsync(int tourId, int exhibitionId, TourExhibitionRequest request);

    /// <summary>
    /// Удаляет запись.
    /// </summary>
    /// <param name="tourId">Идентификатор экскурсии.</param>
    /// <param name="exhibitionId">Идентификатор выставки.</param>
    Task<bool> DeleteAsync(int tourId, int exhibitionId);

}
