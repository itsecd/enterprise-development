namespace FoodDelivery.Application.Contracts.Categories;

/// <summary>
/// Выходной DTO категории блюда.
/// </summary>
public class CategoryDto : IHasId<int>
{
    /// <summary>
    /// Идентификатор категории.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Название категории.
    /// </summary>
    public required string Name { get; set; }
}
