using FoodDelivery.Contracts.Dtos;
using FoodDelivery.Contracts.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FoodDelivery.Api.Controllers;

/// <summary>
/// Контроллер для работы с курьерами службы доставки
/// </summary>
/// <param name="service">Сервис курьеров</param>
[ApiController]
[Route("api/couriers")]
public sealed class CouriersController(ICourierService service)
    : CrudControllerBase<CourierDto, CreateCourierDto>(service, x => x.Id);