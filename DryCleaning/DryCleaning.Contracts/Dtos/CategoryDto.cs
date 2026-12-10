namespace DryCleaning.Contracts.Dtos;

/// <summary>
/// DTO для отображения данных о категории изделия
/// </summary>
/// <param name="Id">Уникальный идентификатор категории</param>
/// <param name="Name">Название категории</param>
/// <param name="CleaningType">Рекомендуемый вид чистки</param>
/// <param name="Price">Стоимость чистки за единицу</param>
public record CategoryDto(int Id, string Name, string CleaningType, decimal Price);
