namespace BeautySalon.Contracts.Messaging;

/// <summary>
/// Событие о создании новой записи, публикуемое в RabbitMQ.
/// </summary>
public class AppointmentCreatedEvent
{
    /// <summary>Идентификатор записи.</summary>
    public int AppointmentId { get; set; }

    /// <summary>Дата и время начала записи.</summary>
    public DateTime StartTime { get; set; }

    /// <summary>Признак постоянного клиента.</summary>
    public bool IsRegularClient { get; set; }

    /// <summary>Идентификатор клиента.</summary>
    public int ClientId { get; set; }

    /// <summary>Идентификатор мастера.</summary>
    public int MasterId { get; set; }

    /// <summary>Идентификатор услуги.</summary>
    public int ServiceId { get; set; }
}