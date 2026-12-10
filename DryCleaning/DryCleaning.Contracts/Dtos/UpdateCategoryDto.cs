namespace DryCleaning.Contracts.Dtos;

/// <summary>
/// DTO для обновления данных категории изделия
/// </summary>
/// <param name="Name">Название категории</param>
/// <param name="CleaningType">Рекомендуемый вид чистки</param>
/// <param name="Price">Стоимость чистки за единицу</param>
public record UpdateCategoryDto(string Name, string CleaningType, decimal Price);
