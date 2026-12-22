using BeautySalon.Domain.Shared.Enums;

namespace BeautySalon.Client.Components;

public sealed class PersonForm
{
    public string LastName { get; set; } = "";
    public string FirstName { get; set; } = "";
    public string? Patronymic { get; set; }
    public Gender? Gender { get; set; }
    public DateOnly? DateOfBirth { get; set; }
    public string? PhoneNumber { get; set; }
}
