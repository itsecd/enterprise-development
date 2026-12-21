namespace VetClinic.Nats;

/// <summary>
/// Настройки подключения и тем брокера сообщений NATS.
/// </summary>
public class NatsOptions
{
    public const string SectionName = "Nats";

    public string RequestSubject { get; set; } = string.Empty;
    public string StreamName { get; set; } = string.Empty;
    public string SubjectName { get; set; } = string.Empty;
    public string ConsumerName { get; set; } = string.Empty;
}