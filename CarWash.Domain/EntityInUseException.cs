namespace CarWash.Domain;

public sealed class EntityInUseException(string message)
    : InvalidOperationException(message)
{
}