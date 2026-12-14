using FitnessClub.Contracts.Dto;

namespace FitnessClub.Client;

/// <summary>
/// Справочник «идентификатор → ФИО» по клиентам и тренерам, чтобы
/// показывать в расписании имена вместо голевых Guid.
/// </summary>
internal sealed record BookingParticipants(Dictionary<Guid, string> Clients, Dictionary<Guid, string> Trainers)
{
    public static async Task<BookingParticipants> LoadAsync(ClubApi api)
    {
        var clients = api.ReadAsync("clients", ClubJson.Default.ClientDtoArray);
        var trainers = api.ReadAsync("trainers", ClubJson.Default.TrainerDtoArray);
        await Task.WhenAll(clients, trainers);

        return new(
            (await clients).OrderBy(c => c.FullName).ToDictionary(c => c.Id, c => c.FullName),
            (await trainers).OrderBy(t => t.FullName).ToDictionary(t => t.Id, t => t.FullName));
    }

    public string ClientName(BookingDto booking) =>
        Clients.GetValueOrDefault(booking.ClientId) ?? "Клиент недоступен";

    public string TrainerName(BookingDto booking) =>
        Trainers.GetValueOrDefault(booking.TrainerId) ?? "Тренер недоступен";
}
