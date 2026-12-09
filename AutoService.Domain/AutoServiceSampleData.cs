namespace AutoService.Domain;

/// <summary>Фиксированный набор демонстрационных данных автосервиса.</summary>
public static class AutoServiceSampleData
{
    /// <summary>Создаёт новое хранилище с автомобилями, клиентами, механиками, видами работ и заказами.</summary>
    /// <returns>Хранилище с согласованными связями между сущностями.</returns>
    public static AutoServiceDataContext Create()
    {
        var vesta = CreateCar(1, 1, "А101АА163", "Lada", "Vesta", 2021);
        var rapid = CreateCar(2, 1, "В202ВВ163", "Škoda", "Rapid", 2019);
        var rio = CreateCar(3, 2, "Е303ЕЕ163", "Kia", "Rio", 2018);
        var solaris = CreateCar(4, 3, "К404КК163", "Hyundai", "Solaris", 2020);
        var polo = CreateCar(5, 4, "М505ММ163", "Volkswagen", "Polo", 2017);
        var logan = CreateCar(6, 5, "Н606НН163", "Renault", "Logan", 2016);
        var focus = CreateCar(7, 6, "О707ОО163", "Ford", "Focus", 2015);
        var corolla = CreateCar(8, 7, "Р808РР163", "Toyota", "Corolla", 2022);
        var granta = CreateCar(9, 8, "С909СС163", "Lada", "Granta", 2023);
        var octavia = CreateCar(10, 9, "Т110ТТ163", "Škoda", "Octavia", 2020);
        var creta = CreateCar(11, 10, "У211УУ163", "Hyundai", "Creta", 2021);

        var ivanov = CreateClient(1, "Иванов Алексей Сергеевич", "+7 000 000-00-01", [vesta, rapid]);
        var alekseeva = CreateClient(2, "Алексеева Мария Игоревна", "+7 000 000-00-02", [rio]);
        var sokolova = CreateClient(3, "Соколова Елена Викторовна", "+7 000 000-00-03", [solaris]);
        var petrov = CreateClient(4, "Петров Дмитрий Андреевич", "+7 000 000-00-04", [polo]);
        var kuznetsov = CreateClient(5, "Кузнецов Павел Олегович", "+7 000 000-00-05", [logan]);
        var morozova = CreateClient(6, "Морозова Анна Романовна", "+7 000 000-00-06", [focus]);
        var volkov = CreateClient(7, "Волков Максим Ильич", "+7 000 000-00-07", [corolla]);
        var vasileva = CreateClient(8, "Васильева Ирина Денисовна", "+7 000 000-00-08", [granta]);
        var nikitin = CreateClient(9, "Никитин Олег Вадимович", "+7 000 000-00-09", [octavia]);
        var orlova = CreateClient(10, "Орлова Наталья Павловна", null, [creta]);
        Client[] clients = [ivanov, alekseeva, sokolova, petrov, kuznetsov, morozova, volkov, vasileva, nikitin, orlova];

        var smirnov = CreateMechanic(1, "0000 000001", "Смирнов Андрей Юрьевич", Specialization.General, 12);
        var popov = CreateMechanic(2, "0000 000002", "Попов Виктор Ильич", Specialization.Engine, 15);
        var egorov = CreateMechanic(3, "0000 000003", "Егоров Денис Олегович", Specialization.Transmission, 9);
        var pavlov = CreateMechanic(4, "0000 000004", "Павлов Роман Сергеевич", Specialization.Electrical, 8);
        var zaitsev = CreateMechanic(5, "0000 000005", "Зайцев Игорь Петрович", Specialization.Bodywork, 17);
        var semenov = CreateMechanic(6, "0000 000006", "Семёнов Артём Львович", Specialization.General, 6);
        var fedorov = CreateMechanic(7, "0000 000007", "Фёдоров Кирилл Олегович", Specialization.Engine, 11);
        var belov = CreateMechanic(8, "0000 000008", "Белов Михаил Игоревич", Specialization.Transmission, 13);
        var komarov = CreateMechanic(9, "0000 000009", "Комаров Сергей Романович", Specialization.Electrical, 7);
        var jarkov = CreateMechanic(10, "0000 000010", "Жарков Илья Андреевич", Specialization.Bodywork, 10);

        var oilChange = CreateWorkType(1, "Замена моторного масла", Specialization.General, 2400m, 45);
        var airFilter = CreateWorkType(2, "Замена воздушного фильтра", Specialization.General, 1100m, 20);
        var brakePads = CreateWorkType(3, "Замена тормозных колодок", Specialization.General, 3600m, 75);
        var alignment = CreateWorkType(4, "Регулировка углов установки колёс", Specialization.General, 2500m, 60);
        var diagnostics = CreateWorkType(5, "Диагностика двигателя", Specialization.Engine, 1800m, 45);
        var sparkPlugs = CreateWorkType(6, "Замена свечей зажигания", Specialization.Engine, 2200m, 60);
        var transmissionOil = CreateWorkType(7, "Замена масла в коробке передач", Specialization.Transmission, 4800m, 90);
        var battery = CreateWorkType(8, "Замена аккумулятора", Specialization.Electrical, 1400m, 30);
        var paint = CreateWorkType(9, "Окраска кузовной детали", Specialization.Bodywork, 12500m, 360);
        var sensor = CreateWorkType(10, "Замена датчика ABS", Specialization.Electrical, 3200m, 75);

        return new()
        {
            Cars = [.. clients.SelectMany(client => client.Cars)],
            WorkTypes = [oilChange, airFilter, brakePads, alignment, diagnostics, sparkPlugs, transmissionOil, battery, paint, sensor],
            Clients = clients,
            Mechanics = [smirnov, popov, egorov, pavlov, zaitsev, semenov, fedorov, belov, komarov, jarkov],
            Orders =
            [
                CreateOrder(1, sokolova, solaris, smirnov, new(2026, 9, 2), [oilChange, airFilter]),
                CreateOrder(2, ivanov, vesta, popov, new(2026, 9, 30), [diagnostics, sparkPlugs], completed: false),
                CreateOrder(3, kuznetsov, logan, egorov, new(2026, 9, 11), [transmissionOil]),
                CreateOrder(4, ivanov, vesta, smirnov, new(2026, 8, 30), [oilChange, brakePads, alignment]),
                CreateOrder(5, alekseeva, rio, smirnov, new(2026, 9, 5), [oilChange, airFilter, brakePads]),
                CreateOrder(6, ivanov, rapid, smirnov, new(2026, 9, 14), [airFilter, brakePads]),
                CreateOrder(7, petrov, polo, popov, new(2026, 9, 10), [diagnostics]),
                CreateOrder(8, morozova, focus, pavlov, new(2026, 9, 12), [battery, sensor]),
                CreateOrder(9, volkov, corolla, zaitsev, new(2026, 9, 15), [paint]),
                CreateOrder(10, vasileva, granta, semenov, new(2026, 9, 16), [oilChange, airFilter, alignment]),
                CreateOrder(11, alekseeva, rio, popov, new(2026, 8, 29), [diagnostics]),
                CreateOrder(12, nikitin, octavia, fedorov, new(2026, 9, 17), [diagnostics, sparkPlugs]),
                CreateOrder(13, orlova, creta, belov, new(2026, 9, 19), [transmissionOil]),
                CreateOrder(14, sokolova, solaris, semenov, new(2026, 10, 1), [oilChange, airFilter], completed: false),
                CreateOrder(15, morozova, focus, komarov, new(2026, 9, 25), [battery]),
                CreateOrder(16, vasileva, granta, semenov, new(2026, 9, 8), [oilChange, brakePads]),
                CreateOrder(17, volkov, corolla, jarkov, new(2026, 9, 26), [paint])
            ]
        };
    }

    private static Car CreateCar(int id, int clientId, string govNumber, string brand, string model, int year)
    {
        return new() { Id = id, ClientId = clientId, GovNumber = govNumber, Brand = brand, Model = model, Year = year };
    }

    private static Client CreateClient(int id, string fullName, string? phone, IReadOnlyList<Car> cars)
    {
        return new() { Id = id, FullName = fullName, Phone = phone, Cars = cars };
    }

    private static Mechanic CreateMechanic(int id, string passportNumber, string fullName, Specialization specialization, int experience)
    {
        return new()
        {
            Id = id,
            PassportNumber = passportNumber,
            FullName = fullName,
            Specialization = specialization,
            Experience = experience
        };
    }

    private static WorkType CreateWorkType(int id, string name, Specialization category, decimal cost, int durationMinutes)
    {
        return new()
        {
            Id = id,
            Name = name,
            Category = category,
            Cost = cost,
            Duration = TimeSpan.FromMinutes(durationMinutes)
        };
    }

    private static Order CreateOrder(
        int id, Client client, Car car, Mechanic mechanic, DateTime receiptDate,
        IReadOnlyList<WorkType> workTypes, bool completed = true)
    {
        return new()
        {
            Id = id,
            Client = client,
            Car = car,
            Mechanic = mechanic,
            ReceiptDate = receiptDate,
            WorkTypes = workTypes,
            IssueDate = completed ? receiptDate.AddDays(1) : null
        };
    }
}
