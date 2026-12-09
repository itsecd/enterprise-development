namespace Vet.Client.Models;

/// <summary>Столбец таблицы с данными сущности</summary>
/// <typeparam name="TItem">Тип записи</typeparam>
/// <param name="Title">Заголовок столбца</param>
/// <param name="Value">Функция вывода значения</param>
public sealed record TableColumn<TItem>(string Title, Func<TItem, string?> Value);
