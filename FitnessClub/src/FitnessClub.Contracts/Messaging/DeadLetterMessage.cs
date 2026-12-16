namespace FitnessClub.Contracts.Messaging;

/// <summary>
/// Содержит сведения о сообщении, обработка которого завершилась ошибкой
/// </summary>
/// <param name="SourceTopic">Имя исходного топика Kafka</param>
/// <param name="Partition">Номер партиции исходного сообщения</param>
/// <param name="Offset">Смещение исходного сообщения в партиции</param>
/// <param name="Key">Ключ исходного сообщения</param>
/// <param name="Payload">Содержимое исходного сообщения</param>
/// <param name="RetryCount">Количество выполненных повторных попыток обработки</param>
/// <param name="ErrorType">Тип исключения, возникшего при обработке</param>
/// <param name="ErrorMessage">Сообщение об ошибке обработки</param>
/// <param name="FailedAt">Дата и время ошибки</param>
public sealed record DeadLetterMessage(
    string SourceTopic,
    int Partition,
    long Offset,
    string? Key,
    string? Payload,
    int RetryCount,
    string ErrorType,
    string ErrorMessage,
    DateTime FailedAt);