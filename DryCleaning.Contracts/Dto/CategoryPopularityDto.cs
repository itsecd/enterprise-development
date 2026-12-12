namespace DryCleaning.Contracts.Dto;

/// <summary>Рейтинги категорий по количеству сданных изделий.</summary>
public class CategoryPopularityDto
{
    /// <summary>До пяти категорий с наибольшим количеством изделий.</summary>
    public required IReadOnlyList<CategoryPopularityEntryDto> MostPopular { get; set; }
    /// <summary>До пяти категорий с наименьшим количеством изделий.</summary>
    public required IReadOnlyList<CategoryPopularityEntryDto> LeastPopular { get; set; }
}
