namespace VetClinic.Domain.Models;

/// <summary>
/// Владелец питомца
/// </summary>
public class Owner
{
    /// <summary>
    /// Идентификатор владельца
    /// </summary>
    public int OwnerId { get; set; }

    /// <summary>
    /// ФИО владельца
    /// </summary>
    public required string OwnerFullName { get; set; }

    /// <summary>
    /// Адрес владельца
    /// </summary>
    public required string OwnerAddress { get; set; }

    /// <summary>
    /// Телефон владельца
    /// </summary>
    public required string OwnerPhone { get; set; }

    /// <summary>
    /// Список питомцев владельца
    /// </summary>
    public List<Pet> Pets { get; set; } = [];
}