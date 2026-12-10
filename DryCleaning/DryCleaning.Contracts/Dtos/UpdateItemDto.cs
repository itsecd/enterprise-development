namespace DryCleaning.Contracts.Dtos;

/// <summary>
/// DTO для обновления данных об изделии
/// </summary>
/// <param name="Name">Наименование изделия</param>
/// <param name="Material">Материал изготовления</param>
/// <param name="CategoryId">Идентификатор категории изделия</param>
public record UpdateItemDto(string Name, string Material, int CategoryId);
