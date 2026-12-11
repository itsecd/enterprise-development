namespace VetClinic.Contracts.Messages;

/// <summary>
/// Данные владельца из контракта на приём
/// </summary>
public sealed record OwnerContract(
    string FullName,
    string PhoneNumber,
    string? Address);
