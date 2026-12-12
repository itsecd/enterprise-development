using FoodDelivery.Contracts.Dtos;
using FoodDelivery.Contracts.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FoodDelivery.Api.Controllers;

/// <summary>
/// Контроллер для работы с клиентами службы доставки
/// </summary>
/// <param name="service">Сервис клиентов</param>
[ApiController]
[Route("api/customers")]
public sealed class CustomersController(ICustomerService service)
    : CrudControllerBase<CustomerDto, CreateCustomerDto>(service, x => x.Id);