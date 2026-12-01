using DryCleaning.Domain.Enum;

namespace DryCleaning.Domain;

/// <summary>
/// Категория изделия.
/// </summary>
public class ItemCategory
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
