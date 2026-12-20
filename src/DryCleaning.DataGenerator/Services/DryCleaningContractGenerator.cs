using Bogus;
using DryCleaning.Contracts.Grpc;
using DryCleaning.DataGenerator.Options;

namespace DryCleaning.DataGenerator.Services;

/// <summary>Сервис генерации gRPC-контрактов химчистки с помощью библиотеки Bogus</summary>
public sealed class DryCleaningContractGenerator
{
    private static readonly string[] _categoryNames =
    [
        "Пальто и плащи",
        "Деловые костюмы",
        "Вечерние платья",
        "Пуховики и куртки",
        "Изделия из кожи и замши",
        "Меховые изделия",
        "Свитера и трикотаж",
        "Рубашки и блузки",
        "Шторы и портьеры",
        "Свадебные платья"
    ];

    private static readonly string[] _cleaningMethods =
    [
        "Деликатная сухая химчистка",
        "Аквачистка с кондиционированием",
        "Биочистка бальзамами",
        "Паровая обработка и отпаривание",
        "Специализированная чистка с водоотталкивающей пропиткой"
    ];

    private static readonly string[] _itemNames =
    [
        "Пальто кашемировое",
        "Костюм-двойка шерстяной",
        "Пуховик зимний",
        "Платье шёлковое",
        "Куртка кожаная",
        "Свитер мериносовый",
        "Рубашка хлопковая",
        "Брюки классические",
        "Пиджак твидовый",
        "Шуба норковая"
    ];

    private static readonly string[] _materials =
    [
        "Шерсть",
        "Кашемир",
        "Хлопок",
        "Шёлк",
        "Натуральная кожа",
        "Полиэстер",
        "Лён",
        "Замша"
    ];


    /// <summary>Формирует последовательность gRPC-сообщений с категориями, клиентами, изделиями и заказами</summary>
    /// <param name="options">Параметры объёма генерации</param>
    /// <returns>Последовательность сообщений для потоковой отправки</returns>
    public IEnumerable<IngestionMessage> GenerateBatch(GeneratorOptions options)
    {
        var faker = new Faker("ru");

        var categoriesCount = Math.Clamp(options.CategoriesCount, 1, _categoryNames.Length);
        var selectedCategories = faker.PickRandom(_categoryNames, categoriesCount).ToList();

        for (var i = 0; i < selectedCategories.Count; i++)
        {
            var externalId = i + 1;
            yield return new IngestionMessage
            {
                Category = new CategoryPayload
                {
                    ExternalId = externalId,
                    Name = $"{selectedCategories[i]} ({faker.Random.AlphaNumeric(4).ToUpperInvariant()})",
                    RecommendedCleaningMethod = faker.PickRandom(_cleaningMethods),
                    CleaningPrice = Math.Round(faker.Random.Double(600, 6500), 2)
                }
            };
        }

        for (var i = 0; i < options.CustomersCount; i++)
        {
            var externalId = i + 1;
            yield return new IngestionMessage
            {
                Customer = new CustomerPayload
                {
                    ExternalId = externalId,
                    FullName = faker.Name.FullName(),
                    PhoneNumber = faker.Phone.PhoneNumber("+7 (9##) ###-##-##")
                }
            };
        }

        for (var i = 0; i < options.ItemsCount; i++)
        {
            var externalId = i + 1;
            yield return new IngestionMessage
            {
                Item = new ItemPayload
                {
                    ExternalId = externalId,
                    Name = faker.PickRandom(_itemNames),
                    Material = faker.PickRandom(_materials),
                    CategoryExternalId = faker.Random.Int(1, selectedCategories.Count)
                }
            };
        }

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        for (var i = 0; i < options.OrdersCount; i++)
        {
            var daysAgo = faker.Random.Int(1, 330);
            var status = i < 3 ? i : faker.Random.Int(0, 2);

            yield return new IngestionMessage
            {
                Order = new OrderPayload
                {
                    CustomerExternalId = faker.Random.Int(1, options.CustomersCount),
                    ItemExternalId = faker.Random.Int(1, options.ItemsCount),
                    ReceivedOn = today.AddDays(-daysAgo).ToString("yyyy-MM-dd"),
                    ProcessingDays = faker.Random.Int(1, 14),
                    Status = status
                }
            };
        }
    }
}