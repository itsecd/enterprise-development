using FoodDelivery.Application.Contracts.Dto;
using FoodDelivery.Application.Contracts.Interfaces;

namespace FoodDelivery.Api.Controllers;

/// <summary>
/// Контроллер для CRUD-операций над позициями заказов
/// </summary>
public class OrderItemController(
    IApplicationService<OrderItemDto, OrderItemCreateUpdateDto, int> crudService,
    ILogger<OrderItemController> logger)
    : CrudControllerBase<OrderItemDto, OrderItemCreateUpdateDto, int>(crudService, logger);
