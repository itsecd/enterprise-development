namespace AutoService.Domain;

/// <summary>Аналитические запросы по данным автосервиса.</summary>
public class AutoServiceQueries
{
    private readonly AutoServiceDataContext _context;

    /// <summary>Создаёт набор запросов для указанного хранилища.</summary>
    /// <param name="context">Данные автосервиса.</param>
    public AutoServiceQueries(AutoServiceDataContext context)
    {
        _context = context;
    }

    /// <summary>Возвращает механиков со специализацией, соответствующей виду работ.</summary>
    /// <param name="workType">Вид работ.</param>
    /// <returns>Список подходящих механиков.</returns>
    public IReadOnlyList<Mechanic> GetMechanicsByWorkType(WorkType workType)
    {
        return [.. _context.Mechanics.Where(mechanic => mechanic.Specialization == workType.Category)];
    }

    /// <summary>Возвращает уникальных клиентов механика в порядке ФИО.</summary>
    /// <param name="mechanic">Механик, обслуживавший клиентов.</param>
    /// <returns>Отсортированный список клиентов.</returns>
    public IReadOnlyList<Client> GetClientsByMechanic(Mechanic mechanic)
    {
        return
        [
            .. _context.Orders
                .Where(order => order.Mechanic.Id == mechanic.Id)
                .Select(order => order.Client)
                .DistinctBy(client => client.Id)
                .OrderBy(client => client.FullName)
                .ThenBy(client => client.Id)
        ];
    }

    /// <summary>Подсчитывает заказы клиентов, обращавшихся хотя бы дважды за последний месяц.</summary>
    /// <param name="referenceDate">Конец периода. Дата месяц назад и конец периода включены.</param>
    /// <returns>Количество заказов за период по каждому клиенту с повторными обращениями.</returns>
    public IReadOnlyDictionary<Client, int> GetRepeatClientsLastMonth(DateTime referenceDate)
    {
        var periodStart = referenceDate.AddMonths(-1);

        return _context.Orders
            .Where(order => order.ReceiptDate >= periodStart && order.ReceiptDate <= referenceDate)
            .GroupBy(order => order.Client.Id)
            .Where(clientOrders => clientOrders.Count() > 1)
            .ToDictionary(clientOrders => clientOrders.First().Client, clientOrders => clientOrders.Count());
    }

    /// <summary>Подсчитывает суммарную стоимость работ в заказе.</summary>
    /// <param name="order">Заказ для расчёта.</param>
    /// <returns>Общая стоимость работ в рублях.</returns>
    public decimal GetTotalOrderCost(Order order)
    {
        return order.WorkTypes.Sum(workType => workType.Cost);
    }

    /// <summary>Возвращает до пяти видов работ по убыванию частоты в заказах.</summary>
    /// <returns>Виды работ. При равной частоте первым идёт меньший идентификатор.</returns>
    public IReadOnlyList<WorkType> GetTop5FrequentWorkTypes()
    {
        return
        [
            .. _context.Orders
                .SelectMany(order => order.WorkTypes)
                .GroupBy(workType => workType.Id)
                .OrderByDescending(workOrders => workOrders.Count())
                .ThenBy(workOrders => workOrders.Key)
                .Take(5)
                .Select(workOrders => workOrders.First())
        ];
    }
}
