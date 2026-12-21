using Bogus;

namespace VetClinic.Generator.Generator;
/// <summary>
/// Класс, который хранит данные для фейкера
/// </summary>
public static class AppointmentGeneratorExtensions
{
    private static readonly string[] _diagnoses =
    [
        "Острый гастрит",
        "Аллергический дерматит",
        "Отит наружного уха",
        "Плановая вакцинация (здоров)",
        "Конъюнктивит",
        "Стоматологический налёт",
        "Вывих коленного сустава",
        "Мочекаменная болезнь",
        "Пироплазмоз",
        "Плановый осмотр после операции"
    ];

    public static string PickDiagnosis(this Faker faker) =>
        faker.PickRandom(_diagnoses);

    public static int PickRoomNumber(this Faker faker) =>
        faker.PickRandom(101, 102, 103, 201, 202);
}