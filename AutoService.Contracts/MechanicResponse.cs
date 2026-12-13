namespace AutoService.Contracts;

/// <summary>Карточка механика.</summary>
/// <param name="Id">Идентификатор записи.</param>
/// <param name="PassportNumber">Серия и номер паспорта.</param>
/// <param name="FullName">Фамилия, имя и отчество.</param>
/// <param name="Specialization">Специализация механика.</param>
/// <param name="Experience">Стаж в годах.</param>
public sealed record MechanicResponse(
    int Id, string PassportNumber, string FullName, SpecializationCode Specialization, int Experience);
