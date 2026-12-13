namespace AutoService.Domain;

/// <summary>Репозиторий видов работ.</summary>
public interface IWorkTypeRepository : IRepository<WorkType>
{
    /// <summary>Загружает виды работ для изменения связей заказа.</summary>
    public Task<IReadOnlyList<WorkType>> FindManyAsync(int[] ids, CancellationToken cancellationToken);
}
