using System.ComponentModel.DataAnnotations;
using DryCleaning.Domain.Enum;

namespace DryCleaning.Contracts.Dto;

/// <summary>Данные для создания или изменения категории.</summary>
public class ItemCategoryEditDto
{
    /// <summary>Название категории.</summary>
    [Required, MaxLength(50)]
    public required string CategoryName { get; set; }

    /// <summary>Рекомендуемый вид чистки.</summary>
    [Required, EnumDataType(typeof(CleaningType))]
    public required CleaningType RecommendedCleaningType { get; set; }

    /// <summary>Стоимость чистки изделия.</summary>
    [Required]
    [Range(typeof(decimal), "1", "10000000", ErrorMessage = "Цена должна быть от 1 до 10 000 000.")]
    public required decimal Price { get; set; }
}
