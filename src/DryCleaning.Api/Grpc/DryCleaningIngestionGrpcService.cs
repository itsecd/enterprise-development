using DryCleaning.Application.Exceptions;
using DryCleaning.Application.Interfaces;
using DryCleaning.Contracts.Grpc;
using Grpc.Core;

namespace DryCleaning.Api.Grpc;

/// <summary>gRPC-сервис потокового приёма сгенерированных контрактов химчистки</summary>
/// <param name="ingestionService">Сервис обработки потока контрактов</param>
/// <param name="logger">Логгер</param>
public sealed class DryCleaningIngestionGrpcService(
    IIngestionService ingestionService,
    ILogger<DryCleaningIngestionGrpcService> logger) : DryCleaningIngestion.DryCleaningIngestionBase
{
    /// <inheritdoc />
    public override async Task<IngestionSummary> StreamContracts(
        IAsyncStreamReader<IngestionMessage> requestStream,
        ServerCallContext context)
    {
        try
        {
            var summary = await ingestionService.ProcessStreamAsync(
                requestStream.ReadAllAsync(context.CancellationToken),
                context.CancellationToken);

            logger.LogInformation(
                "Поток gRPC обработан: сохранено {Categories} категорий, {Customers} клиентов, {Items} изделий и {Orders} заказов",
                summary.CategoriesAdded,
                summary.CustomersAdded,
                summary.ItemsAdded,
                summary.OrdersAdded);

            return summary;
        }
        catch (IngestionValidationException ex)
        {
            throw new RpcException(new Status(StatusCode.InvalidArgument, ex.Message));
        }
    }
}