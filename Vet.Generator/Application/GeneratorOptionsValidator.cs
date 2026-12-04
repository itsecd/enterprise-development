using Microsoft.Extensions.Options;

namespace Vet.Generator.Application;

/// <summary>
/// Проверяет настройки генератора записей на приём
/// </summary>
public sealed class GeneratorOptionsValidator : IValidateOptions<GeneratorOptions>
{
    /// <summary>
    /// Проверяет значения настроек генератора
    /// </summary>
    /// <param name="name">Имя экземпляра настроек</param>
    /// <param name="options">Проверяемые настройки</param>
    /// <returns>Результат проверки настроек</returns>
    public ValidateOptionsResult Validate(string? name, GeneratorOptions options)
    {
        var errors = new List<string>();
        if (options.IntervalSeconds <= 0)
        {
            errors.Add("Generator:IntervalSeconds должен быть больше нуля");
        }

        if (options.BatchSize <= 0)
        {
            errors.Add("Generator:BatchSize должен быть больше нуля");
        }

        if (options.PetIds is null || options.PetIds.Length == 0 || options.PetIds.Any(id => id <= 0))
        {
            errors.Add("Generator:PetIds должен содержать положительные идентификаторы");
        }

        if (options.VeterinarianIds is null || options.VeterinarianIds.Length == 0 || options.VeterinarianIds.Any(id => id <= 0))
        {
            errors.Add("Generator:VeterinarianIds должен содержать положительные идентификаторы");
        }

        return errors.Count == 0
            ? ValidateOptionsResult.Success
            : ValidateOptionsResult.Fail(errors);
    }
}
