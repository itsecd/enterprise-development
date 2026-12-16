namespace FitnessClub.Contracts.Exceptions;

/// <summary>
/// Представляет ошибку, возникшую при публикации события
/// </summary>
/// <param name="message">Сообщение с описанием ошибки публикации</param>
/// <param name="isTransient">
/// <see langword="true"/>, если повторная попытка может завершиться успешно;
/// иначе - <see langword="false"/>
/// </param>
/// <param name="innerException">Исключение, вызвавшее ошибку публикации</param>
public sealed class EventPublicationException(
    string message,
    bool isTransient,
    Exception innerException)
    : Exception(message, innerException)
{
    /// <summary>
    /// Показывает, является ли ошибка публикации временной
    /// и может ли повторная попытка помочь
    /// </summary>
    /// <value>
    /// <see langword="true"/>, если операцию можно повторить;
    /// иначе - <see langword="false"/>
    /// </value>
    public bool IsTransient { get; } = isTransient;
}