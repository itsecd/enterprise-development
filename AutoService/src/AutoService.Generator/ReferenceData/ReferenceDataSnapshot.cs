using AutoService.Contracts.Dto;

namespace AutoService.Generator.ReferenceData;

/// <summary>
/// Записи, на которые могут ссылаться сгенерированные заказы
/// </summary>
/// <param name="Cars">Автомобили</param>
/// <param name="Mechanics">Механики</param>
/// <param name="WorkTypes">Виды работ</param>
public record ReferenceDataSnapshot(
    IReadOnlyList<CarDto> Cars,
    IReadOnlyList<MechanicDto> Mechanics,
    IReadOnlyList<WorkTypeDto> WorkTypes);
