using Bogus;
using DryCleaning.Contracts.Grpc;
using DryCleaning.DataGenerator.Options;

namespace DryCleaning.DataGenerator.Services;

/// <summary>Сервис генерации gRPC-контрактов химчистки с помощью библиотеки Bogus</summary>
public sealed class DryCleaningContractGenerator
{
    private sealed record CategoryPreset(
        string Name,
        string CleaningMethod,
        double MinPrice,
        double MaxPrice,
        (string ItemName, string Material)[] Items);

    private static readonly CategoryPreset[] _presets =
    [
        new("Пальто и плащи", "Деликатная сухая химчистка", 2000, 4500,
        [
            ("Пальто кашемировое", "Кашемир"),
            ("Пальто двубортное", "Шерсть"),
            ("Плащ классический", "Хлопок")
        ]),
        new("Деловые костюмы", "Деликатная сухая химчистка", 1800, 3800,
        [
            ("Костюм-двойка шерстяной", "Шерсть"),
            ("Костюм льняной", "Лён"),
            ("Пиджак твидовый", "Шерсть")
        ]),
        new("Вечерние платья", "Биочистка бальзамами", 1700, 4200,
        [
            ("Платье шёлковое", "Шёлк"),
            ("Платье коктейльное", "Вискоза"),
            ("Платье вечернее", "Шифон")
        ]),
        new("Пуховики и куртки", "Аквачистка с кондиционированием", 1500, 3500,
        [
            ("Пуховик зимний", "Полиэстер"),
            ("Куртка демисезонная", "Нейлон"),
            ("Куртка стёганая", "Полиэстер")
        ]),
        new("Изделия из кожи и замши", "Специализированная чистка с водоотталкивающей пропиткой", 3500, 6500,
        [
            ("Куртка кожаная", "Натуральная кожа"),
            ("Дублёнка короткая", "Овчина"),
            ("Плащ замшевый", "Замша")
        ]),
        new("Меховые изделия", "Деликатная чистка меха", 4500, 6500,
        [
            ("Шуба норковая", "Мех норки"),
            ("Жилет меховой", "Мех лисы"),
            ("Полушубок мутоновый", "Мутон")
        ]),
        new("Рубашки и блузки", "Аквачистка с кондиционированием", 600, 1400,
        [
            ("Рубашка хлопковая", "Хлопок"),
            ("Сорочка офисная", "Хлопок"),
            ("Блузка шёлковая", "Шёлк")
        ]),
        new("Шторы и портьеры", "Аквачистка с кондиционированием", 2500, 5500,
        [
            ("Шторы портьерные", "Жаккард"),
            ("Шторы бархатные", "Хлопок"),
            ("Тюль оконный", "Полиэстер")
        ])
    ];

    /// <summary>Формирует последовательность gRPC-сообщений с категориями, клиентами, изделиями и заказами</summary>
    /// <param name="options">Параметры объёма генерации</param>
    /// <returns>Последовательность сообщений для потоковой отправки</returns>
    public IEnumerable<IngestionMessage> GenerateBatch(GeneratorOptions options)
    {
        var faker = new Faker("ru");

        var categoriesCount = Math.Clamp(options.CategoriesCount, 1, _presets.Length);
        var selectedPresets = faker.PickRandom(_presets, categoriesCount).ToList();

        for (var i = 0; i < selectedPresets.Count; i++)
        {
            var preset = selectedPresets[i];
            yield return new IngestionMessage
            {
                Category = new CategoryPayload
                {
                    ExternalId = i + 1,
                    Name = $"{preset.Name} ({faker.Random.AlphaNumeric(4).ToUpperInvariant()})",
                    RecommendedCleaningMethod = preset.CleaningMethod,
                    CleaningPrice = Math.Round(faker.Random.Double(preset.MinPrice, preset.MaxPrice), 2)
                }
            };
        }

        for (var i = 0; i < options.CustomersCount; i++)
        {
            yield return new IngestionMessage
            {
                Customer = new CustomerPayload
                {
                    ExternalId = i + 1,
                    FullName = faker.Name.FullName(),
                    PhoneNumber = faker.Phone.PhoneNumber("+7 (9##) ###-##-##")
                }
            };
        }

        for (var i = 0; i < options.ItemsCount; i++)
        {
            var categoryIndex = faker.Random.Int(0, selectedPresets.Count - 1);
            var (itemName, material) = faker.PickRandom(selectedPresets[categoryIndex].Items);

            yield return new IngestionMessage
            {
                Item = new ItemPayload
                {
                    ExternalId = i + 1,
                    Name = itemName,
                    Material = material,
                    CategoryExternalId = categoryIndex + 1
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