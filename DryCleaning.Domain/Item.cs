namespace DryCleaning.Domain;

/// <summary>
/// Изделие
/// </summary>
public class Item
{
    /// <summary>Идентификатор категории.</summary>
    public int CategoryId { get; set; }

    /// <summary>Идентификатор изделия.</summary>
    public int ItemId { get; set; }
    /// <summary>Название изделия.</summary>
    public required string Name { get; set; }
    /// <summary>Материал изделия.</summary>
    public required string Material { get; set; }
    /// <summary>Категория изделия.</summary>
    public required ItemCategory Category { get; set; }
}
