namespace DryCleaning.Contracts.Dtos;

/// <summary>
/// DTO для создания новой категории изделия
/// </summary>
/// <param name="Name">Название категории</param>
/// <param name="CleaningType">Рекомендуемый вид чистки</param>
/// <param name="Price">Стоимость чистки за единицу</param>
public record CreateCategoryDto(string Name, string CleaningType, decimal Price);
