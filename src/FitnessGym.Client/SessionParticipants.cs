using FitnessGym.Contracts.Dto;

namespace FitnessGym.Client;

internal sealed record SessionParticipants(Dictionary<int, string> Clients, Dictionary<int, string> Trainers)
{
    public static async Task<SessionParticipants> LoadAsync(GymApi api)
    {
        var clients = api.ReadAsync("clients", GymJson.Default.ClientDtoArray);
        var trainers = api.ReadAsync("trainers", GymJson.Default.TrainerDtoArray);
        await Task.WhenAll(clients, trainers);

        return new(
            (await clients).OrderBy(c => c.FullName).ToDictionary(c => c.Id, c => c.FullName),
            (await trainers).OrderBy(t => t.FullName).ToDictionary(t => t.Id, t => t.FullName));
    }

    public string ClientName(TrainingSessionDto session) =>
        Clients.GetValueOrDefault(session.ClientId) ?? "Клиент недоступен";

    public string TrainerName(TrainingSessionDto session) =>
        Trainers.GetValueOrDefault(session.TrainerId) ?? "Тренер недоступен";
}
