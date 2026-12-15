using Bogus;
using CarWash.Contracts.Messaging;
using CarWash.Shared.Enums;

namespace CarWash.Generator;

/// <summary>
/// Генератор случайных контрактов заказов на основе Bogus.
/// При создании формирует набор клиентов с автомобилями, а контракты строит из него,
/// поэтому один клиент и один автомобиль встречаются в заказах многократно
/// </summary>
public class OrderContractGenerator
{
    private const string PlateLetters = "АВЕКМНОРСТУХ";

    private static readonly string[] _plateRegions = ["63", "163", "763", "77", "177", "50", "78", "97", "116", "02"];

    private static readonly CarModel[] _carModels =
    [
        new("Lada Vesta", CarCategory.Passenger),
        new("Toyota Camry", CarCategory.Passenger),
        new("Kia Rio", CarCategory.Passenger),
        new("Volkswagen Polo", CarCategory.Passenger),
        new("Skoda Octavia", CarCategory.Passenger),
        new("BMW X5", CarCategory.Suv),
        new("Geely Monjaro", CarCategory.Suv),
        new("Renault Duster", CarCategory.Suv),
        new("Mercedes Sprinter", CarCategory.Minivan),
        new("Hyundai Starex", CarCategory.Minivan),
        new("KAMAZ 5490", CarCategory.Truck),
        new("GAZelle Next", CarCategory.Truck)
    ];

    // Те же услуги, что в начальных данных сервера: при совпадении названия и категории
    // сервер использует уже существующую услугу
    private static readonly ServiceInfo[] _services =
    [
        new("Экспресс-мойка", CarCategory.Passenger, 600m, 20),
        new("Комплексная мойка", CarCategory.Passenger, 1400m, 45),
        new("Химчистка салона", CarCategory.Passenger, 4500m, 90),
        new("Обработка воском", CarCategory.Passenger, 500m, 15),
        new("Стандартная мойка SUV", CarCategory.Suv, 1100m, 35),
        new("Полировка кузова", CarCategory.Suv, 3500m, 75),
        new("Мойка двигателя", CarCategory.Suv, 1200m, 30),
        new("Мойка днища", CarCategory.Suv, 900m, 25),
        new("Мойка грузовика", CarCategory.Truck, 2800m, 60),
        new("Мойка минивэна", CarCategory.Minivan, 1800m, 50)
    ];

    private readonly Faker _faker = new("ru");
    private readonly List<ClientProfile> _clients = [];
    private readonly int _boxCount;

    /// <summary>
    /// Создаёт генератор и набор клиентов с автомобилями
    /// </summary>
    /// <param name="options">Настройки генератора</param>
    public OrderContractGenerator(GeneratorOptions options)
    {
        _boxCount = Math.Max(1, options.BoxCount);

        var usedPlates = new HashSet<string>();
        for (var i = 0; i < Math.Max(1, options.ClientPoolSize); i++)
        {
            var person = new Person("ru");
            var cars = new List<CarProfile>();
            var carsCount = _faker.Random.Number(1, 2);
            while (cars.Count < carsCount)
            {
                var plate = GeneratePlate();
                if (!usedPlates.Add(plate))
                {
                    continue;
                }

                cars.Add(new CarProfile(plate, _faker.Random.ArrayElement(_carModels)));
            }

            var phone = $"+7{_faker.Random.Number(900, 999)}{_faker.Random.Number(1000000, 9999999)}";
            _clients.Add(new ClientProfile($"{person.LastName} {person.FirstName}", phone, cars));
        }
    }

    /// <summary>
    /// Генерирует заданное количество контрактов
    /// </summary>
    /// <param name="count">Количество контрактов</param>
    /// <returns>Контракты заказов</returns>
    public IEnumerable<OrderContract> Generate(int count)
        => Enumerable.Range(0, count).Select(_ => GenerateOne());

    private OrderContract GenerateOne()
    {
        var client = _faker.Random.ListItem(_clients);
        var car = _faker.Random.ListItem(client.Cars);

        // Услуга подбирается под категорию автомобиля
        var suitableServices = _services.Where(s => s.Category == car.Model.Category).ToArray();
        var service = _faker.Random.ArrayElement(suitableServices);

        // Время начала: от полутора часов назад до трёх часов вперёд, с точностью до минуты
        var startTime = DateTime.Now.AddMinutes(_faker.Random.Number(-90, 180));
        startTime = startTime.AddTicks(-(startTime.Ticks % TimeSpan.TicksPerMinute));

        return new OrderContract
        {
            ClientFullName = client.FullName,
            ClientPhone = client.Phone,
            LicensePlate = car.LicensePlate,
            CarBrand = car.Model.Brand,
            ServiceName = service.Name,
            ServiceCategory = service.Category,
            ServicePrice = service.Price,
            ServiceDurationMinutes = service.DurationMinutes,
            StartTime = startTime,
            BoxNumber = _faker.Random.Number(1, _boxCount)
        };
    }

    // Госномер в формате "А123ВС163": буква, три цифры, две буквы, код региона
    private string GeneratePlate()
    {
        var first = _faker.Random.String2(1, PlateLetters);
        var digits = _faker.Random.Number(0, 999).ToString("D3");
        var last = _faker.Random.String2(2, PlateLetters);
        var region = _faker.Random.ArrayElement(_plateRegions);
        return $"{first}{digits}{last}{region}";
    }

    private sealed record CarModel(string Brand, CarCategory Category);

    private sealed record ServiceInfo(string Name, CarCategory Category, decimal Price, int DurationMinutes);

    private sealed record CarProfile(string LicensePlate, CarModel Model);

    private sealed record ClientProfile(string FullName, string Phone, List<CarProfile> Cars);
}
