using System.Globalization;

namespace AutoService.Web.Client.Services;

internal static class Display
{
    private static readonly CultureInfo _russian = CultureInfo.GetCultureInfo("ru-RU");

    public static string Date(DateTimeOffset? value)
    {
        return value?.UtcDateTime.ToString("dd.MM.yyyy, HH:mm", _russian) ?? "—";
    }

    public static bool Matches(string value, string query)
    {
        return value.Contains(query.Trim(), StringComparison.CurrentCultureIgnoreCase);
    }
}
