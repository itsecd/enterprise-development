namespace AutoService.Application;

/// <summary>Данные операции не прошли проверку.</summary>
/// <param name="errors">Ошибки по полям.</param>
public sealed class InputValidationException(IReadOnlyDictionary<string, string[]> errors) : Exception("Validation failed.")
{
    /// <summary>Ошибки по полям.</summary>
    public IReadOnlyDictionary<string, string[]> Errors { get; } = errors;
}
