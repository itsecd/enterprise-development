namespace VetClinic.Domain.Interfaces;

/// <summary>
/// Выполняет несколько изменений и проверку контракта в одной транзакции
/// </summary>
public interface IClinicTransaction
{
    public Task<T> ExecuteSerializableAsync<T>(
        Func<CancellationToken, Task<T>> operation,
        CancellationToken cancellationToken = default);
}
