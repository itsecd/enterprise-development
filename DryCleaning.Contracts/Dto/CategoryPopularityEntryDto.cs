namespace DryCleaning.Contracts.Dto;

/// <summary>Количество изделий одной категории в рейтинге.</summary>
public class CategoryPopularityEntryDto
{
    /// <summary>Идентификатор категории.</summary>
    public int CategoryId { get; set; }
    /// <summary>Название категории.</summary>
    public required string CategoryName { get; set; }
    /// <summary>Количество сданных изделий за период.</summary>
    public int ItemCount { get; set; }
}
