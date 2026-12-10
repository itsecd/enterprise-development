namespace DryCleaning.Contracts.Dtos;

/// <summary>
/// DTO для отчета по популярности категорий изделий
/// </summary>
/// <param name="CategoryName">Название категории</param>
/// <param name="OrdersCount">Количество заказов по категории</param>
public record CategoryPopularityDto(string CategoryName, int OrdersCount);
