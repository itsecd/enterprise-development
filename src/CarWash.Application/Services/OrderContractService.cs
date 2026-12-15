using System.ComponentModel.DataAnnotations;
using CarWash.Contracts.Interfaces;
using CarWash.Contracts.Messaging;
using CarWash.Domain.Entities;
using CarWash.Domain.Interfaces;

namespace CarWash.Application.Services;

/// <summary>
/// Сервис обработки контрактов заказов, полученных от генератора
/// </summary>
/// <param name="clientRepository">Репозиторий клиентов</param>
/// <param name="carRepository">Репозиторий автомобилей</param>
/// <param name="serviceRepository">Репозиторий услуг</param>
/// <param name="orderRepository">Репозиторий заказов</param>
public class OrderContractService(
    IClientRepository clientRepository,
    ICarRepository carRepository,
    IServiceRepository serviceRepository,
    IOrderRepository orderRepository) : IOrderContractService
{
    /// <inheritdoc />
    public async Task<int> ImportAsync(OrderContract contract)
    {
        Validator.ValidateObject(contract, new ValidationContext(contract), validateAllProperties: true);

        var client = await clientRepository.FindByFullNameAndPhoneAsync(contract.ClientFullName, contract.ClientPhone)
            ?? await clientRepository.AddAsync(new Client
            {
                FullName = contract.ClientFullName,
                Phone = contract.ClientPhone
            });

        var car = await carRepository.FindByLicensePlateAsync(contract.LicensePlate);
        if (car is null)
        {
            car = await carRepository.AddAsync(new Car
            {
                LicensePlate = contract.LicensePlate,
                Brand = contract.CarBrand
            });

            // Новый автомобиль закрепляем за клиентом из контракта
            client.Cars.Add(car);
            await clientRepository.UpdateAsync(client);
        }

        var service = await serviceRepository.FindByNameAndCategoryAsync(contract.ServiceName, contract.ServiceCategory)
            ?? await serviceRepository.AddAsync(new Service
            {
                Name = contract.ServiceName,
                Category = contract.ServiceCategory,
                Price = contract.ServicePrice,
                DurationMinutes = contract.ServiceDurationMinutes
            });

        var order = await orderRepository.AddAsync(new Order
        {
            Client = client,
            Car = car,
            Service = service,
            StartTime = contract.StartTime,
            BoxNumber = contract.BoxNumber
        });

        return order.Id;
    }
}
