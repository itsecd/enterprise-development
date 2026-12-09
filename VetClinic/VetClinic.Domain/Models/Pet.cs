namespace VetClinic.Domain.Models;

/// <summary>
/// Данные о питомце
/// </summary>
public class Pet
{
    /// <summary>
    ///  Идентификатор питомца
    /// </summary>
    public int PetId { get; set; }

    /// <summary>
    ///  Кличка
    /// </summary>
    public required string PetName { get; set; }

    /// <summary>
    ///  Вид 
    /// </summary>
    public AnimalSpecies Species { get; set; }

    /// <summary>
    /// Порода
    /// </summary>
    public Breed? Breed { get; set; }

    /// <summary>
    /// Дата рождения
    /// </summary>
    public DateTime PetBirthDate { get; set; }

    /// <summary>
    /// Вес 
    /// </summary>
    public double Weight { get; set; }

    /// <summary>
    /// Владелец 
    /// </summary>
    public Owner? Owner { get; set; }

}
