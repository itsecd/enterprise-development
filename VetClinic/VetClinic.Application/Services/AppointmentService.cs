using VetClinic.Application.Exceptions;
using VetClinic.Application.Mapping;
using VetClinic.Contracts.Dto.Appointments;
using VetClinic.Contracts.Services;
using VetClinic.Domain.Models;
using VetClinic.Domain.Repositories;

namespace VetClinic.Application.Services;

/// <summary>
/// Сервис записей на прием, проверяет питомца, врача и занятость кабинета
/// </summary>
/// <param name="appointments">Репозиторий записей на прием</param>
/// <param name="pets">Репозиторий питомцев</param>
/// <param name="vets">Репозиторий ветеринаров</param>
/// <param name="transaction">Транзакция проверки и сохранения записи</param>
public class AppointmentService(
    IAppointmentRepository appointments,
    IPetRepository pets,
    IVetRepository vets,
    IClinicTransaction transaction) : IAppointmentService
{
    /// <inheritdoc/>
    public async Task<IReadOnlyList<AppointmentDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var all = await appointments.GetAllAsync(cancellationToken);
        return [.. all.Select(a => a.ToDto())];
    }

    /// <inheritdoc/>
    public async Task<AppointmentDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await appointments.GetByIdAsync(id, cancellationToken);
        return entity?.ToDto();
    }

    /// <inheritdoc/>
    public Task<AppointmentDto> CreateAsync(AppointmentEditDto dto, CancellationToken cancellationToken = default) =>
        transaction.ExecuteSerializableAsync(async token =>
        {
            await EnsureRoomAvailableAsync(dto, exceptId: null, token);
            var entity = dto.ToEntity();
            entity.Pet = await GetPetAsync(dto.PetId, token);
            entity.Vet = await GetVetAsync(dto.VetId, token);
            var created = await appointments.CreateAsync(entity, token);
            return created.ToDto();
        }, cancellationToken);

    /// <inheritdoc/>
    public Task<AppointmentDto?> UpdateAsync(int id, AppointmentEditDto dto, CancellationToken cancellationToken = default) =>
        transaction.ExecuteSerializableAsync<AppointmentDto?>(async token =>
        {
            var entity = await appointments.GetByIdAsync(id, token);
            if (entity is null)
            {
                return null;
            }

            if (entity.RoomNumber != dto.RoomNumber || entity.DateTime != dto.DateTime)
            {
                await EnsureRoomAvailableAsync(dto, id, token);
            }

            entity.Pet = await GetPetAsync(dto.PetId, token);
            entity.Vet = await GetVetAsync(dto.VetId, token);
            entity.Apply(dto);
            await appointments.SaveChangesAsync(token);
            return entity.ToDto();
        }, cancellationToken);

    /// <inheritdoc/>
    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default) =>
        await appointments.DeleteAsync(id, cancellationToken);

    private async Task EnsureRoomAvailableAsync(
        AppointmentEditDto dto, int? exceptId, CancellationToken cancellationToken)
    {
        if (await appointments.RoomSlotExistsAsync(dto.RoomNumber, dto.DateTime, exceptId, cancellationToken))
        {
            throw new ConflictException("Кабинет уже занят на указанное время");
        }
    }

    /// <summary>
    /// Найти питомца или сообщить, что его нет
    /// </summary>
    /// <param name="petId">Идентификатор питомца</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <exception cref="KeyNotFoundException">Питомец не найден</exception>
    private async Task<Pet> GetPetAsync(int petId, CancellationToken cancellationToken) =>
        await pets.GetByIdAsync(petId, cancellationToken)
        ?? throw new KeyNotFoundException($"Питомец с идентификатором {petId} не найден");

    /// <summary>
    /// Найти ветеринара или сообщить, что его нет
    /// </summary>
    /// <param name="vetId">Идентификатор ветеринара</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <exception cref="KeyNotFoundException">Ветеринар не найден</exception>
    private async Task<Vet> GetVetAsync(int vetId, CancellationToken cancellationToken) =>
        await vets.GetByIdAsync(vetId, cancellationToken)
        ?? throw new KeyNotFoundException($"Ветеринар с идентификатором {vetId} не найден");
}
