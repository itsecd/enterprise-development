using FitnessGym.Contracts.Dtos;
using FitnessGym.Contracts.Import;
using FitnessGym.Contracts.Interfaces;
using FitnessGym.Domain.Entities;
using FitnessGym.Domain.Enums;
using FitnessGym.Domain.Interfaces;

namespace FitnessGym.Application.Services;

/// <summary>
/// Сервис импорта сгенерированных записей на занятия
/// </summary>
public class SessionImportService(
    IClientRepository clientRepository,
    ITrainerRepository trainerRepository,
    ITrainingSessionRepository sessionRepository) : ISessionImportService
{
    /// <summary>
    /// Получить справочные данные для генерации контрактов
    /// </summary>
    public async Task<TrainingReferences> GetReferencesAsync(CancellationToken cancellationToken = default)
    {
        var clients = await clientRepository.GetAllAsync();
        var trainers = await trainerRepository.GetAllAsync();

        return new TrainingReferences(
            clients.Select(client => client.Id).ToList(),
            trainers.Select(trainer => trainer.Id).ToList(),
            Enum.GetNames<Hall>());
    }

    /// <summary>
    /// Проверить и сохранить пакет записей на занятия
    /// </summary>
    public async Task<SessionImportResult> ImportAsync(
        IReadOnlyCollection<TrainingSessionEditDto> sessions,
        CancellationToken cancellationToken = default)
    {
        if (sessions.Count == 0)
        {
            return new SessionImportResult(0, 0);
        }

        var clients = (await clientRepository.GetAllAsync()).ToDictionary(client => client.Id);
        var trainers = (await trainerRepository.GetAllAsync()).ToDictionary(trainer => trainer.Id);

        var validSessions = new List<TrainingSession>();
        var rejectedCount = 0;

        foreach (var dto in sessions)
        {
            if (!TryCreateSession(dto, clients, trainers, out var session))
            {
                rejectedCount++;
                continue;
            }

            validSessions.Add(session);
        }

        if (validSessions.Count > 0)
        {
            await sessionRepository.AddRangeAsync(validSessions);
        }

        return new SessionImportResult(validSessions.Count, rejectedCount);
    }

    private static bool TryCreateSession(
        TrainingSessionEditDto dto,
        IReadOnlyDictionary<int, Client> clients,
        IReadOnlyDictionary<int, Trainer> trainers,
        out TrainingSession session)
    {
        session = null!;

        if (!clients.TryGetValue(dto.ClientId, out var client) ||
            !trainers.TryGetValue(dto.TrainerId, out var trainer))
        {
            return false;
        }

        if (!Enum.TryParse<Hall>(dto.Hall, ignoreCase: true, out var hall))
        {
            return false;
        }

        if (dto.EndsTraining <= dto.StartsTraining)
        {
            return false;
        }

        session = new TrainingSession
        {
            Client = client,
            Trainer = trainer,
            StartsTraining = dto.StartsTraining,
            EndsTraining = dto.EndsTraining,
            HallName = hall,
            IsTrial = dto.IsTrial
        };

        return true;
    }
}
