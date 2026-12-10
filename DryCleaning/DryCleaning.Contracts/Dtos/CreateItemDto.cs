namespace DryCleaning.Contracts.Dtos;

/// <summary>
/// DTO для создания нового изделия
/// </summary>
/// <param name="Name">Наименование изделия</param>
/// <param name="Material">Материал изготовления</param>
/// <param name="CategoryId">Идентификатор категории изделия</param>
public record CreateItemDto(string Name, string Material, int CategoryId);
