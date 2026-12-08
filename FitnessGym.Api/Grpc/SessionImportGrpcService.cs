using FitnessGym.Contracts.Dtos;
using FitnessGym.Contracts.Grpc;
using FitnessGym.Contracts.Interfaces;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;

namespace FitnessGym.Api.Grpc;

/// <summary>
/// Принимает сгенерированные записи на занятия по gRPC
/// </summary>
public class SessionImportGrpcService(
    ISessionImportService importService,
    ILogger<SessionImportGrpcService> logger) : SessionImportGrpc.SessionImportGrpcBase
{
    /// <summary>
    /// Возвращает справочные данные для генерации контрактов
    /// </summary>
    public override async Task<GetReferencesResponse> GetReferences(
        GetReferencesRequest request,
        ServerCallContext context)
    {
        var references = await importService.GetReferencesAsync(context.CancellationToken);

        var response = new GetReferencesResponse();
        response.ClientIds.AddRange(references.ClientIds);
        response.TrainerIds.AddRange(references.TrainerIds);
        response.Halls.AddRange(references.Halls);

        return response;
    }

    /// <summary>
    /// Принимает поток пакетов записей и сохраняет их
    /// </summary>
    public override async Task<ImportSessionsResponse> ImportSessions(
        IAsyncStreamReader<SessionBatch> requestStream,
        ServerCallContext context)
    {
        var importedCount = 0;
        var rejectedCount = 0;
        var batchNumber = 0;

        await foreach (var batch in requestStream.ReadAllAsync(context.CancellationToken))
        {
            batchNumber++;

            var sessions = batch.Sessions.Select(ToDto).ToList();
            var result = await importService.ImportAsync(sessions, context.CancellationToken);

            importedCount += result.ImportedCount;
            rejectedCount += result.RejectedCount;

            logger.LogInformation(
                "Пакет {Number}: сохранено {Imported}, отклонено {Rejected}",
                batchNumber,
                result.ImportedCount,
                result.RejectedCount);
        }

        logger.LogInformation(
            "Импорт завершён: сохранено {Imported}, отклонено {Rejected}",
            importedCount,
            rejectedCount);

        return new ImportSessionsResponse
        {
            ImportedCount = importedCount,
            RejectedCount = rejectedCount
        };
    }

    private static TrainingSessionEditDto ToDto(SessionContract contract) => new(
        contract.ClientId,
        contract.TrainerId,
        ToDateTime(contract.StartsTraining),
        ToDateTime(contract.EndsTraining),
        contract.Hall,
        contract.IsTrial);

    private static DateTime ToDateTime(Timestamp? value) =>
        value is null
            ? default
            : DateTime.SpecifyKind(value.ToDateTime(), DateTimeKind.Unspecified);
}
