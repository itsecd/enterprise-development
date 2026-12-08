using FitnessGym.Contracts.Dtos;
using FitnessGym.Contracts.Grpc;

namespace FitnessGym.Generator.Host;

/// <summary>
/// Преобразование сгенерированных записей в gRPC-контракт
/// </summary>
internal static class SessionContractMapper
{
    /// <summary>
    /// Преобразовать запись на занятие в контракт передачи
    /// </summary>
    public static SessionContract ToContract(TrainingSessionEditDto dto) => new()
    {
        ClientId = dto.ClientId,
        TrainerId = dto.TrainerId,
        StartsTraining = ToTimestamp(dto.StartsTraining),
        EndsTraining = ToTimestamp(dto.EndsTraining),
        Hall = dto.Hall,
        IsTrial = dto.IsTrial
    };

    private static Google.Protobuf.WellKnownTypes.Timestamp ToTimestamp(DateTime value) =>
        Google.Protobuf.WellKnownTypes.Timestamp.FromDateTime(
            DateTime.SpecifyKind(value, DateTimeKind.Utc));
}
