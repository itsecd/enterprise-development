using FoodDelivery.Contracts.Dtos;
using FoodDelivery.Contracts.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FoodDelivery.Api.Controllers;

/// <summary>
/// Контроллер для работы с заказами службы доставки
/// </summary>
/// <param name="service">Сервис заказов</param>
[ApiController]
[Route("api/orders")]
public sealed class OrdersController(IOrderService service)
    : CrudControllerBase<OrderDto, CreateOrderDto>(service, x => x.Id);