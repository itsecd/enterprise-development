namespace VetClinic.Contracts.Messages;

/// <summary>
/// Контракт записи на приём, который генератор отправляет в Kafka
/// </summary>
public sealed record AppointmentContract(
    Guid ExternalId,
    OwnerContract Owner,
    PetContract Pet,
    VeterinarianContract Veterinarian,
    DateTime VisitDateTime,
    string RoomNumber,
    bool IsFollowUp)
{
    /// <summary>
    /// Топик с корректными контрактами
    /// </summary>
    public const string Topic = "vetclinic.appointments";

    /// <summary>
    /// Топик с контрактами, которые не удалось сохранить
    /// </summary>
    public const string DeadLetterTopic = "vetclinic.appointments.invalid";
}
