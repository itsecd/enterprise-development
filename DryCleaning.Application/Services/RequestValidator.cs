using System.ComponentModel.DataAnnotations;

namespace DryCleaning.Application.Services;

internal static class RequestValidator
{
    internal static void Validate(object request)
    {
        ArgumentNullException.ThrowIfNull(request);
        Validator.ValidateObject(request, new ValidationContext(request), validateAllProperties: true);
    }
}
