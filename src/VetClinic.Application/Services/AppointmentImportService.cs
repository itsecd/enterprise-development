using Microsoft.Extensions.Logging;
using VetClinic.Contracts.Appointments;
using VetClinic.Contracts.Messages;
using VetClinic.Contracts.Owners;
using VetClinic.Contracts.Pets;
using VetClinic.Contracts.Veterinarians;
using VetClinic.Domain.Exceptions;
using VetClinic.Domain.Interfaces;

namespace VetClinic.Application.Services;

/// <summary>
/// Сохраняет контракт генератора: владельца, питомца, врача и запись на приём
/// </summary>
public sealed class AppointmentImportService(
    IOwnerService owners,
    IPetService pets,
    IVeterinarianService veterinarians,
    IAppointmentService appointments,
    IProcessedContractRepository processedContracts,
    IClinicTransaction transaction,
    ILogger<AppointmentImportService> logger)
{
    /// <summary>
    /// Импортирует контракт один раз; повторная доставка возвращает false
    /// </summary>
    public Task<bool> ImportAsync(AppointmentContract contract, CancellationToken cancellationToken = default)
    {
        if (contract.ExternalId == Guid.Empty)
        {
            throw new DomainRuleException("Идентификатор контракта не задан.");
        }

        return transaction.ExecuteSerializableAsync(async token =>
        {
            if (await processedContracts.ExistsAsync(contract.ExternalId, token))
            {
                logger.LogInformation("Контракт {ExternalId} уже обработан", contract.ExternalId);
                return false;
            }

            var owner = await owners.CreateAsync(new OwnerEditDto
            {
                FullName = contract.Owner.FullName,
                PhoneNumber = contract.Owner.PhoneNumber,
                Address = contract.Owner.Address
            }, token);

            var pet = await pets.CreateAsync(new PetEditDto
            {
                Name = contract.Pet.Name,
                BreedId = contract.Pet.BreedId,
                OwnerId = owner.Id,
                BirthDate = contract.Pet.BirthDate,
                Weight = contract.Pet.Weight
            }, token);

            var veterinarian = await veterinarians.CreateAsync(new VeterinarianEditDto
            {
                PassportNumber = contract.Veterinarian.PassportNumber,
                FullName = contract.Veterinarian.FullName,
                SpecializationId = contract.Veterinarian.SpecializationId,
                BirthYear = contract.Veterinarian.BirthYear,
                ExperienceYears = contract.Veterinarian.ExperienceYears
            }, token);

            await appointments.CreateAsync(new AppointmentEditDto
            {
                PetId = pet.Id,
                VeterinarianId = veterinarian.Id,
                VisitDateTime = contract.VisitDateTime,
                RoomNumber = contract.RoomNumber,
                IsFollowUp = contract.IsFollowUp
            }, token);

            await processedContracts.AddAsync(
                contract.ExternalId,
                DateTime.SpecifyKind(DateTime.UtcNow, DateTimeKind.Unspecified),
                token);

            logger.LogInformation(
                "Контракт {ExternalId} сохранён: приём питомца {PetId} у врача {VeterinarianId}",
                contract.ExternalId,
                pet.Id,
                veterinarian.Id);

            return true;
        }, cancellationToken);
    }
}
