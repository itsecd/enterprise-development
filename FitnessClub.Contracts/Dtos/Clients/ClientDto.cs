
using FitnessClub.Contracts.Enums;

namespace FitnessClub.Contracts.Dtos.Clients;

/// <summary>
/// Данные клиента для передачи через API.
/// </summary>
/// <param name="Id">Идентификатор клиента.</param>
/// <param name="PassportNumber">Номер паспорта клиента.</param>
/// <param name="FullName">ФИО клиента.</param>
/// <param name="Gender">Пол клиента.</param>
/// <param name="BirthDate">Дата рождения клиента.</param>
/// <param name="PhoneNumber">Контактный номер телефона клиента</param>
/// <param name="SubscriptionStartDate">Дата начала действия абонемента.</param>
/// <param name="SubscriptionEndDate">Дата окончания действия абонемента.</param>
public record ClientDto(
    int Id,
    string PassportNumber,
    string FullName,
    Gender Gender,
    DateOnly BirthDate,
    string PhoneNumber,
    DateOnly SubscriptionStartDate,
    DateOnly SubscriptionEndDate);
