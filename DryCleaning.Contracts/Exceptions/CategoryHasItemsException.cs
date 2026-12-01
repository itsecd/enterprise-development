namespace DryCleaning.Contracts.Exceptions;

/// <summary>Ошибка удаления категории, к которой относятся изделия.</summary>
public class CategoryHasItemsException(int categoryId)
    : InvalidOperationException("Нельзя удалить категорию, которая используется изделиями")
{
    /// <summary>Идентификатор категории.</summary>
    public int CategoryId { get; } = categoryId;
}
