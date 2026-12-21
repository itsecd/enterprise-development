using FitnessGym.Application.Exceptions;

namespace FitnessGym.Application.Common;

/// <summary>
/// Разбор строковых значений перечислений
/// </summary>
public static class EnumParser
{
    /// <summary>
    /// Разбирает значение перечисления без учёта регистра, а в тексте ошибки перечисляет допустимые варианты
    /// </summary>
    /// <param name="value">Строковое значение из запроса</param>
    /// <param name="parameterName">Название параметра для текста ошибки</param>
    /// <typeparam name="TEnum">Тип перечисления</typeparam>
    public static TEnum ParseOrThrow<TEnum>(string value, string parameterName)
        where TEnum : struct, Enum
    {
        if (Enum.TryParse<TEnum>(value, ignoreCase: true, out var result) && Enum.IsDefined(result))
        {
            return result;
        }

        var allowedValues = string.Join(", ", Enum.GetNames<TEnum>());

        throw new BadRequestException(
            $"Недопустимое значение для {parameterName}: {value}. Допустимые значения: {allowedValues}");
    }
}
