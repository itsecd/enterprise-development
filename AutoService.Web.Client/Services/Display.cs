using System.Globalization;
using AutoService.Contracts;

namespace AutoService.Web.Client.Services;

internal static class Display
{
    private static readonly CultureInfo _russian = CultureInfo.GetCultureInfo("ru-RU");

    public static string Date(DateTimeOffset? value)
    {
        return value?.UtcDateTime.ToString("dd.MM.yyyy, HH:mm", _russian) ?? "—";
    }

    public static string Money(decimal value)
    {
        return value.ToString("N2", _russian) + " ₽";
    }

    public static string Specialization(SpecializationCode value)
    {
        return value switch
        {
            SpecializationCode.Engine => "Двигатель",
            SpecializationCode.Transmission => "Трансмиссия",
            SpecializationCode.Electrical => "Электрика",
            SpecializationCode.Bodywork => "Кузов",
            SpecializationCode.General => "Общее обслуживание",
            _ => value.ToString()
        };
    }

    public static DateTimeOffset AsUtc(DateTime date) => new(DateTime.SpecifyKind(date, DateTimeKind.Utc));

    public static bool Matches(string value, string query)
    {
        return value.Contains(query.Trim(), StringComparison.CurrentCultureIgnoreCase);
    }
}
