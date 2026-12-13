using System.ComponentModel.DataAnnotations;

namespace AutoService.Application;

internal static class InputValidation
{
    public static void Validate(object input)
    {
        List<ValidationResult> errors = [];
        if (Validator.TryValidateObject(input, new ValidationContext(input), errors, validateAllProperties: true))
        {
            return;
        }

        var problems = errors.SelectMany(error => error.MemberNames.DefaultIfEmpty("body")
                .Select(member => new { Member = member, Message = error.ErrorMessage ?? "Invalid value." }))
            .GroupBy(error => error.Member)
            .ToDictionary(group => group.Key, group => group.Select(error => error.Message).ToArray());

        throw new InputValidationException(problems);
    }

    public static InputValidationException Invalid(string field, string message)
    {
        return new(new Dictionary<string, string[]> { [field] = [message] });
    }
}
