namespace DryCleaning.Contracts.Dto;

/// <summary>Карточка изделия с категорией.</summary>
public class ItemDto
{
    /// <summary>Идентификатор изделия.</summary>
    public int ItemId { get; set; }
    /// <summary>Название изделия.</summary>
    public required string Name { get; set; }
    /// <summary>Материал изделия.</summary>
    public required string Material { get; set; }
    /// <summary>Категория изделия.</summary>
    public required ItemCategoryDto Category { get; set; }
}
