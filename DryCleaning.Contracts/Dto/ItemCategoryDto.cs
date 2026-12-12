using DryCleaning.Domain.Enum;

namespace DryCleaning.Contracts.Dto;

/// <summary>Категория изделия и условия чистки.</summary>
public class ItemCategoryDto
{
    /// <summary>Идентификатор категории.</summary>
    public int CategoryId { get; set; }
    /// <summary>Название категории.</summary>
    public required string CategoryName { get; set; }
    /// <summary>Рекомендуемый вид чистки.</summary>
    public required CleaningType RecommendedCleaningType { get; set; }
    /// <summary>Стоимость чистки изделия.</summary>
    public required decimal Price { get; set; }
}
