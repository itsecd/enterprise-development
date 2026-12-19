namespace FoodDelivery.Contracts;

/// <summary>
/// Данные категории блюд.
/// </summary>
/// <param name="Id">Идентификатор записи.</param>
/// <param name="Name">Название.</param>
public record CategoryDto(int Id, string Name);
