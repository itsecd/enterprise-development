using System.ComponentModel.DataAnnotations;
using Vet.Contracts.Enums;

namespace Vet.Client.Models;

/// <summary>Поля формы владельца</summary>
internal sealed class OwnerForm
{
    /// <summary>ФИО</summary>
    [Required(ErrorMessage = "Укажите ФИО")]
    [StringLength(150, MinimumLength = 2, ErrorMessage = "ФИО должно содержать от 2 до 150 символов")]
    public string FullName { get; set; } = "";

    /// <summary>Адрес владельца</summary>
    [MaxLength(250, ErrorMessage = "Адрес не должен превышать 250 символов")]
    public string? Address { get; set; }

    /// <summary>Номер телефона</summary>
    [Required(ErrorMessage = "Укажите телефон")]
    [Phone(ErrorMessage = "Проверьте номер телефона")]
    [MaxLength(25, ErrorMessage = "Телефон не должен превышать 25 символов")]
    public string PhoneNumber { get; set; } = "";
}

/// <summary>Поля формы породы</summary>
internal sealed class BreedForm
{
    /// <summary>Название</summary>
    [Required(ErrorMessage = "Укажите название породы")]
    [MaxLength(100, ErrorMessage = "Название не должно превышать 100 символов")]
    public string Name { get; set; } = "";

    /// <summary>Вид животного</summary>
    public Species Species { get; set; } = Species.Cat;
}

/// <summary>Поля формы специализации</summary>
internal sealed class SpecializationForm
{
    /// <summary>Название</summary>
    [Required(ErrorMessage = "Укажите название специализации")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Название должно содержать от 2 до 100 символов")]
    public string Name { get; set; } = "";

    /// <summary>Виды животных</summary>
    [MinLength(1, ErrorMessage = "Выберите хотя бы один вид")]
    public Species[] Species { get; set; } = [];
}

/// <summary>Поля формы питомца</summary>
internal sealed class PetForm
{
    /// <summary>Кличка питомца</summary>
    [Required(ErrorMessage = "Укажите кличку")]
    [MaxLength(100, ErrorMessage = "Кличка не должна превышать 100 символов")]
    public string Name { get; set; } = "";

    /// <summary>Вид животного</summary>
    public Species Species { get; set; } = Species.Cat;

    /// <summary>Идентификатор породы</summary>
    [Range(1, int.MaxValue, ErrorMessage = "Выберите породу")]
    public int BreedId { get; set; }

    /// <summary>Дата рождения питомца</summary>
    public DateOnly? BirthDate { get; set; }

    /// <summary>Масса тела в килограммах</summary>
    [Range(0.01, 500.0, ErrorMessage = "Укажите вес от 0,01 до 500 кг")]
    public double? BodyWeight { get; set; }

    /// <summary>Идентификатор владельца</summary>
    [Range(1, int.MaxValue, ErrorMessage = "Выберите владельца")]
    public int OwnerId { get; set; }
}

/// <summary>Поля формы ветеринара</summary>
internal sealed class VeterinarianForm
{
    /// <summary>Номер паспорта</summary>
    [Required(ErrorMessage = "Укажите номер паспорта")]
    [StringLength(20, MinimumLength = 4, ErrorMessage = "Номер паспорта должен содержать от 4 до 20 символов")]
    public string PassportNumber { get; set; } = "";

    /// <summary>ФИО</summary>
    [Required(ErrorMessage = "Укажите ФИО")]
    [StringLength(150, MinimumLength = 2, ErrorMessage = "ФИО должно содержать от 2 до 150 символов")]
    public string FullName { get; set; } = "";

    /// <summary>Идентификатор специализации</summary>
    [Range(1, int.MaxValue, ErrorMessage = "Выберите специализацию")]
    public int SpecializationId { get; set; }

    /// <summary>Год рождения ветеринара</summary>
    [Range(1900, 2015, ErrorMessage = "Укажите год рождения от 1900 до 2015")]
    public int BirthYear { get; set; } = 1990;

    /// <summary>Стаж работы в годах</summary>
    [Range(0, 80, ErrorMessage = "Укажите стаж от 0 до 80 лет")]
    public int WorkExperience { get; set; }
}
