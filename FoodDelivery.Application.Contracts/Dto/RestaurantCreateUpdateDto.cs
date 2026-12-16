namespace FoodDelivery.Application.Contracts.Dto;

/// <summary>
/// DTO для создания или обновления ресторана
/// </summary>
public class RestaurantCreateUpdateDto
{
    /// <summary>
    /// Название ресторана
    /// </summary>
    public required string Name { get; set; }

    /// <summary>
    /// Адрес ресторана
    /// </summary>
    public required string Address { get; set; }

    /// <summary>
    /// Рейтинг ресторана
    /// </summary>
    public double? Rating { get; set; }

    /// <summary>
    /// Часы работы ресторана
    /// </summary>
    public required string WorkingHours { get; set; }
}
