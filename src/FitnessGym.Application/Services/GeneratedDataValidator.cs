using System.ComponentModel.DataAnnotations;
using FitnessGym.Contracts.Generation;

namespace FitnessGym.Application.Services;

/// <summary>
/// Проверяет все DTO и внутренние ссылки до первой записи в базу данных.
/// </summary>
public static class GeneratedDataValidator
{
    public static void Validate(GeneratedDataBatch batch)
    {
        if (batch.MessageId == Guid.Empty || batch.Version != 1)
        {
            throw new ValidationException("Не указан идентификатор пакета или не поддерживается его версия.");
        }

        ValidateItems(batch.Specializations);
        ValidateItems(batch.Clients);
        ValidateItems(batch.Trainers);
        ValidateItems(batch.Sessions);

        foreach (var trainer in batch.Trainers)
        {
            ValidateReference(trainer.SpecializationId, batch.Specializations.Count, "специализация");
        }
        foreach (var session in batch.Sessions)
        {
            ValidateReference(session.ClientId, batch.Clients.Count, "клиент");
            ValidateReference(session.TrainerId, batch.Trainers.Count, "тренер");
        }
    }

    private static void ValidateItems<T>(IReadOnlyList<T>? items)
    {
        if (items is null || items.Count is < 1 or > GenerationProtocol.MaxItemsPerCollection)
        {
            throw new ValidationException("В каждой коллекции должно быть от 1 до 1000 записей.");
        }
        foreach (var item in items)
        {
            if (item is null)
            {
                throw new ValidationException("Пакет содержит пустую запись.");
            }
            Validator.ValidateObject(item, new ValidationContext(item), validateAllProperties: true);
        }
    }

    private static void ValidateReference(int? index, int count, string name)
    {
        if (index is null || index < 0 || index >= count)
        {
            throw new ValidationException($"В пакете не найдена связанная запись: {name}.");
        }
    }
}
