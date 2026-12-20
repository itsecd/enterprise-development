using DryCleaning.Contracts.Grpc;
using DryCleaning.Domain.Entities;
using DryCleaning.Domain.Enums;
using DryCleaning.Infrastructure.Data;
using Grpc.Core;

namespace DryCleaning.Api.Grpc;

/// <summary>gRPC-сервис потокового приёма сгенерированных контрактов химчистки</summary>
/// <param name="dbContext">Контекст базы данных PostgreSQL</param>
/// <param name="logger">Логгер</param>
public sealed class DryCleaningIngestionGrpcService(
    DryCleaningDbContext dbContext,
    ILogger<DryCleaningIngestionGrpcService> logger) : DryCleaningIngestion.DryCleaningIngestionBase
{
    /// <inheritdoc />
    public override async Task<IngestionSummary> StreamContracts(
        IAsyncStreamReader<IngestionMessage> requestStream,
        ServerCallContext context)
    {
        var cancellationToken = context.CancellationToken;

        var categoryMap = new Dictionary<int, ItemCategory>();
        var customerMap = new Dictionary<int, Customer>();
        var itemMap = new Dictionary<int, Item>();

        var categoriesAdded = 0;
        var customersAdded = 0;
        var itemsAdded = 0;
        var ordersAdded = 0;

        await foreach (var message in requestStream.ReadAllAsync(cancellationToken))
        {
            switch (message.PayloadCase)
            {
                case IngestionMessage.PayloadOneofCase.Category:
                    {
                        var category = new ItemCategory
                        {
                            Id = 0,
                            Name = message.Category.Name,
                            RecommendedCleaningMethod = message.Category.RecommendedCleaningMethod,
                            CleaningPrice = Math.Round((decimal)message.Category.CleaningPrice, 2)
                        };
                        dbContext.Categories.Add(category);
                        categoryMap[message.Category.ExternalId] = category;
                        categoriesAdded++;
                        break;
                    }

                case IngestionMessage.PayloadOneofCase.Customer:
                    {
                        var customer = new Customer
                        {
                            Id = 0,
                            FullName = message.Customer.FullName,
                            PhoneNumber = message.Customer.PhoneNumber
                        };
                        dbContext.Customers.Add(customer);
                        customerMap[message.Customer.ExternalId] = customer;
                        customersAdded++;
                        break;
                    }

                case IngestionMessage.PayloadOneofCase.Item:
                    {
                        if (!categoryMap.TryGetValue(message.Item.CategoryExternalId, out var category))
                        {
                            throw new RpcException(new Status(
                                StatusCode.InvalidArgument,
                                $"Категория с внешним идентификатором {message.Item.CategoryExternalId} не найдена в потоке."));
                        }

                        var item = new Item
                        {
                            Id = 0,
                            Name = message.Item.Name,
                            Material = message.Item.Material,
                            Category = category
                        };
                        dbContext.Items.Add(item);
                        itemMap[message.Item.ExternalId] = item;
                        itemsAdded++;
                        break;
                    }

                case IngestionMessage.PayloadOneofCase.Order:
                    {
                        if (!customerMap.TryGetValue(message.Order.CustomerExternalId, out var customer))
                        {
                            throw new RpcException(new Status(
                                StatusCode.InvalidArgument,
                                $"Клиент с внешним идентификатором {message.Order.CustomerExternalId} не найден в потоке."));
                        }

                        if (!itemMap.TryGetValue(message.Order.ItemExternalId, out var item))
                        {
                            throw new RpcException(new Status(
                                StatusCode.InvalidArgument,
                                $"Изделие с внешним идентификатором {message.Order.ItemExternalId} не найдено в потоке."));
                        }

                        if (!DateOnly.TryParse(message.Order.ReceivedOn, out var receivedOn))
                        {
                            throw new RpcException(new Status(
                                StatusCode.InvalidArgument,
                                $"Некорректный формат даты приёма: '{message.Order.ReceivedOn}'."));
                        }

                        var orderStatus = (OrderStatus)message.Order.Status;
                        if (!Enum.IsDefined(orderStatus))
                        {
                            throw new RpcException(new Status(
                                StatusCode.InvalidArgument,
                                $"Некорректный статус заказа: {message.Order.Status}."));
                        }

                        var order = new Order
                        {
                            Id = 0,
                            Customer = customer,
                            Item = item,
                            ReceivedOn = receivedOn,
                            ProcessingDays = message.Order.ProcessingDays,
                            Status = orderStatus
                        };
                        dbContext.Orders.Add(order);
                        ordersAdded++;
                        break;
                    }
            }
        }

        await dbContext.SaveChangesAsync(cancellationToken);

        logger.LogInformation(
            "Поток gRPC обработан: сохранено {Categories} категорий, {Customers} клиентов, {Items} изделий и {Orders} заказов.",
            categoriesAdded,
            customersAdded,
            itemsAdded,
            ordersAdded);

        return new IngestionSummary
        {
            CategoriesAdded = categoriesAdded,
            CustomersAdded = customersAdded,
            ItemsAdded = itemsAdded,
            OrdersAdded = ordersAdded
        };
    }
}