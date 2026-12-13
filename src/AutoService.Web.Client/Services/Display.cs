using System.Globalization;
using AutoService.Contracts.Dtos;
using AutoService.Contracts.Enums;

namespace AutoService.Web.Client.Services;

internal static class Display
{
    private static readonly CultureInfo _russian = CultureInfo.GetCultureInfo("ru-RU");

    public static string Date(DateTimeOffset? date) => date?.ToUniversalTime().ToString("dd.MM.yyyy HH:mm", _russian) ?? "—";

    public static string Money(decimal amount) => $"{amount.ToString("N2", _russian)} ₽";

    public static string Car(CarDto car) => $"{car.Brand} {car.Model} · {car.RegistrationNumber}";

    public static string Specialty(Specialization value) => value switch
    {
        Specialization.Maintenance => "Техобслуживание",
        Specialization.Engine => "Двигатель",
        Specialization.Transmission => "Трансмиссия",
        Specialization.Electrical => "Электрика",
        Specialization.Body => "Кузов",
        Specialization.Tires => "Шины",
        _ => value.ToString()
    };

    public static string Error(HttpRequestException error) => error.StatusCode is null
        ? "Не удалось получить ответ от сервера. Попробуйте ещё раз."
        : error.Message;
}
