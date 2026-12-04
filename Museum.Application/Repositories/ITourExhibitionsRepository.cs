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
    IReadOnlyList<TourExhibitionResponse> GetAll();

    /// <summary>
    /// Возвращает запись по идентификатору.
    /// </summary>
    /// <param name="tourId">Идентификатор экскурсии.</param>
    /// <param name="exhibitionId">Идентификатор выставки.</param>
    TourExhibitionResponse? GetById(int tourId, int exhibitionId);

    /// <summary>
    /// Создаёт запись.
    /// </summary>
    /// <param name="request">Данные запроса.</param>
    (RepositoryChangeResult Status, TourExhibitionResponse? Response) Create(TourExhibitionRequest request);

    /// <summary>
    /// Изменяет запись.
    /// </summary>
    /// <param name="tourId">Идентификатор экскурсии.</param>
    /// <param name="exhibitionId">Идентификатор выставки.</param>
    /// <param name="request">Данные запроса.</param>
    RepositoryChangeResult Update(int tourId, int exhibitionId, TourExhibitionRequest request);

    /// <summary>
    /// Удаляет запись.
    /// </summary>
    /// <param name="tourId">Идентификатор экскурсии.</param>
    /// <param name="exhibitionId">Идентификатор выставки.</param>
    bool Delete(int tourId, int exhibitionId);

}
