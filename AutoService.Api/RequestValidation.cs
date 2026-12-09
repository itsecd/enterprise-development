using System.ComponentModel.DataAnnotations;

namespace AutoService.Api;

internal static class RequestValidation
{
    public static RouteHandlerBuilder ValidateBody<T>(this RouteHandlerBuilder route) where T : class
    {
        return route.AddEndpointFilter(async (invocation, next) =>
        {
            var input = invocation.Arguments.OfType<T>().SingleOrDefault();
            if (input is null)
            {
                return DatabaseWrites.Invalid("body", "A request body is required.");
            }

            List<ValidationResult> errors = [];
            if (Validator.TryValidateObject(input, new ValidationContext(input), errors, validateAllProperties: true))
            {
                return await next(invocation);
            }

            var problems = errors.SelectMany(error => error.MemberNames.DefaultIfEmpty("body")
                    .Select(member => new { Member = member, Message = error.ErrorMessage ?? "Invalid value." }))
                .GroupBy(error => error.Member)
                .ToDictionary(errors => errors.Key, errors => errors.Select(error => error.Message).ToArray());

            return Results.ValidationProblem(problems);
        });
    }
}
