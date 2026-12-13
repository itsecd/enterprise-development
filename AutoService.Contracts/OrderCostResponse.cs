namespace AutoService.Contracts;

/// <summary>Суммарная стоимость работ по заказу.</summary>
/// <param name="OrderId">Идентификатор заказа.</param>
/// <param name="TotalCost">Итоговая стоимость в рублях.</param>
public sealed record OrderCostResponse(int OrderId, decimal TotalCost);
