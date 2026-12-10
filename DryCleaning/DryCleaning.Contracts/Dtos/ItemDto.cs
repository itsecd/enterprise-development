namespace DryCleaning.Contracts.Dtos;

/// <summary>
/// DTO для отображения данных об изделии
/// </summary>
/// <param name="Id">Уникальный идентификатор изделия</param>
/// <param name="Name">Наименование изделия</param>
/// <param name="Material">Материал изготовления</param>
/// <param name="CategoryId">Идентификатор категории изделия</param>
/// <param name="CategoryName">Название категории изделия</param>
public record ItemDto(int Id, string Name, string Material, int CategoryId, string CategoryName);
