using DryCleaning.Application.Exceptions;
using DryCleaning.Application.Interfaces;
using DryCleaning.Contracts.Grpc;
using DryCleaning.Domain.Entities;
using DryCleaning.Domain.Enums;
using DryCleaning.Domain.Interfaces;

namespace DryCleaning.Application.Services;

/// <summary>Реализация сервиса обработки и сохранения потока импортируемых контрактов</summary>
/// <param name="ingestionRepository">Репозиторий пакетного сохранения</param>
public sealed class IngestionService(IIngestionRepository ingestionRepository) : IIngestionService
{
    /// <inheritdoc />
    public async Task<IngestionSummary> ProcessStreamAsync(
        IAsyncEnumerable<IngestionMessage> messages,
        CancellationToken cancellationToken = default)
    {
        var categoryMap = new Dictionary<int, ItemCategory>();
        var customerMap = new Dictionary<int, Customer>();
        var itemMap = new Dictionary<int, Item>();
        var orders = new List<Order>();

        await foreach (var message in messages.WithCancellation(cancellationToken))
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
                        categoryMap[message.Category.ExternalId] = category;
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
                        customerMap[message.Customer.ExternalId] = customer;
                        break;
                    }

                case IngestionMessage.PayloadOneofCase.Item:
                    {
                        if (!categoryMap.TryGetValue(message.Item.CategoryExternalId, out var category))
                        {
                            throw new IngestionValidationException(
                                $"Категория с внешним идентификатором {message.Item.CategoryExternalId} не найдена в потоке.");
                        }

                        var item = new Item
                        {
                            Id = 0,
                            Name = message.Item.Name,
                            Material = message.Item.Material,
                            Category = category
                        };
                        itemMap[message.Item.ExternalId] = item;
                        break;
                    }

                case IngestionMessage.PayloadOneofCase.Order:
                    {
                        if (!customerMap.TryGetValue(message.Order.CustomerExternalId, out var customer))
                        {
                            throw new IngestionValidationException(
                                $"Клиент с внешним идентификатором {message.Order.CustomerExternalId} не найден в потоке.");
                        }

                        if (!itemMap.TryGetValue(message.Order.ItemExternalId, out var item))
                        {
                            throw new IngestionValidationException(
                                $"Изделие с внешним идентификатором {message.Order.ItemExternalId} не найдено в потоке.");
                        }

                        if (!DateOnly.TryParse(message.Order.ReceivedOn, out var receivedOn))
                        {
                            throw new IngestionValidationException(
                                $"Некорректный формат даты приёма: '{message.Order.ReceivedOn}'.");
                        }

                        var orderStatus = (OrderStatus)message.Order.Status;
                        if (!Enum.IsDefined(orderStatus))
                        {
                            throw new IngestionValidationException(
                                $"Некорректный статус заказа: {message.Order.Status}.");
                        }

                        orders.Add(new Order
                        {
                            Id = 0,
                            Customer = customer,
                            Item = item,
                            ReceivedOn = receivedOn,
                            ProcessingDays = message.Order.ProcessingDays,
                            Status = orderStatus
                        });
                        break;
                    }
            }
        }

        await ingestionRepository.SaveBatchAsync(
            categoryMap.Values,
            customerMap.Values,
            itemMap.Values,
            orders,
            cancellationToken);

        return new IngestionSummary
        {
            CategoriesAdded = categoryMap.Count,
            CustomersAdded = customerMap.Count,
            ItemsAdded = itemMap.Count,
            OrdersAdded = orders.Count
        };
    }
}