namespace Salon.Generator.Generation;

/// <summary>
/// Идентификаторы клиентов, мастеров и услуг из начальных данных сервера.
/// Сервер создаёт эти объекты с фиксированными идентификаторами по порядковому номеру 1-10,
/// а генератор не ссылается на серверные проекты, поэтому повторяет ту же схему.
/// Схема должна совпадать с методами ClientId, MasterId и ServiceId в DataSeed
/// </summary>
public static class SeedIds
{
    /// <summary>
    /// Идентификатор клиента по порядковому номеру
    /// </summary>
    /// <param name="number">Порядковый номер клиента</param>
    /// <returns>Идентификатор клиента</returns>
    public static Guid Client(int number) => Build(1, number);

    /// <summary>
    /// Идентификатор мастера по порядковому номеру
    /// </summary>
    /// <param name="number">Порядковый номер мастера</param>
    /// <returns>Идентификатор мастера</returns>
    public static Guid Master(int number) => Build(2, number);

    /// <summary>
    /// Идентификатор услуги по порядковому номеру
    /// </summary>
    /// <param name="number">Порядковый номер услуги</param>
    /// <returns>Идентификатор услуги</returns>
    public static Guid Service(int number) => Build(3, number);

    private static Guid Build(int kind, int number) => new($"00000000-0000-0000-{kind:D4}-{number:D12}");
}
