namespace FitnessClub.Application.Exceptions;
/// <summary>
/// Операция противоречит текущему состоянию данных
/// </summary>
/// <param name="message">Сообщение об ошибке</param>
/// <param name="innerException">Исходное исключение, если оно есть</param>
public class ConflictException(string message, Exception? innerException = null)
    : Exception(message, innerException);
