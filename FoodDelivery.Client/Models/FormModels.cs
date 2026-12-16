using System.ComponentModel.DataAnnotations;
using FoodDelivery.Application.Contracts.Dto;
using FoodDelivery.Domain.Enums;

namespace FoodDelivery.Client.Models;

/// <summary>
/// Модель формы создания и редактирования категории блюд
/// </summary>
public class DishCategoryFormModel
{
    /// <summary>
    /// Наименование категории
    /// </summary>
    [Required(ErrorMessage = "Укажите название категории")]
    [StringLength(100, ErrorMessage = "Максимальная длина — 100 символов")]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Преобразовать форму в DTO запроса
    /// </summary>
    public DishCategoryCreateUpdateDto ToDto()
    {
        return new DishCategoryCreateUpdateDto
        {
            Name = Name.Trim()
        };
    }
}

/// <summary>
/// Модель формы создания и редактирования ресторана
/// </summary>
public class RestaurantFormModel
{
    /// <summary>
    /// Название ресторана
    /// </summary>
    [Required(ErrorMessage = "Укажите название ресторана")]
    [StringLength(150, ErrorMessage = "Максимальная длина — 150 символов")]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Адрес ресторана
    /// </summary>
    [Required(ErrorMessage = "Укажите адрес ресторана")]
    [StringLength(250, ErrorMessage = "Максимальная длина — 250 символов")]
    public string Address { get; set; } = string.Empty;

    /// <summary>
    /// Рейтинг ресторана
    /// </summary>
    [Range(0, 5, ErrorMessage = "Рейтинг должен быть от 0 до 5")]
    public double? Rating { get; set; } = 4.5;

    /// <summary>
    /// Часы работы ресторана
    /// </summary>
    [Required(ErrorMessage = "Укажите часы работы")]
    [StringLength(50, ErrorMessage = "Максимальная длина — 50 символов")]
    public string WorkingHours { get; set; } = "10:00 - 22:00";

    /// <summary>
    /// Преобразовать форму в DTO запроса
    /// </summary>
    public RestaurantCreateUpdateDto ToDto()
    {
        return new RestaurantCreateUpdateDto
        {
            Name = Name.Trim(),
            Address = Address.Trim(),
            Rating = Rating,
            WorkingHours = WorkingHours.Trim()
        };
    }
}

/// <summary>
/// Модель формы создания и редактирования блюда
/// </summary>
public class DishFormModel
{
    /// <summary>
    /// Название блюда
    /// </summary>
    [Required(ErrorMessage = "Укажите название блюда")]
    [StringLength(150, ErrorMessage = "Максимальная длина — 150 символов")]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Вес блюда в граммах
    /// </summary>
    [Range(1, 10000, ErrorMessage = "Вес должен быть больше 0")]
    public int Weight { get; set; } = 300;

    /// <summary>
    /// Цена блюда
    /// </summary>
    [Range(1, 100000, ErrorMessage = "Цена должна быть больше 0")]
    public decimal Price { get; set; } = 350;

    /// <summary>
    /// Идентификатор категории
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "Выберите категорию блюда")]
    public int CategoryId { get; set; }

    /// <summary>
    /// Идентификатор ресторана
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "Выберите ресторан")]
    public int RestaurantId { get; set; }

    /// <summary>
    /// Преобразовать форму в DTO запроса
    /// </summary>
    public DishCreateUpdateDto ToDto()
    {
        return new DishCreateUpdateDto
        {
            Name = Name.Trim(),
            Weight = Weight,
            Price = Price,
            CategoryId = CategoryId,
            RestaurantId = RestaurantId
        };
    }
}

/// <summary>
/// Модель формы создания и редактирования клиента
/// </summary>
public class CustomerFormModel
{
    /// <summary>
    /// ФИО клиента
    /// </summary>
    [Required(ErrorMessage = "Укажите ФИО клиента")]
    [StringLength(150, ErrorMessage = "Максимальная длина — 150 символов")]
    public string FullName { get; set; } = string.Empty;

    /// <summary>
    /// Номер телефона клиента
    /// </summary>
    [Required(ErrorMessage = "Укажите номер телефона")]
    [StringLength(30, ErrorMessage = "Максимальная длина — 30 символов")]
    public string PhoneNumber { get; set; } = string.Empty;

    /// <summary>
    /// Адрес доставки клиента
    /// </summary>
    [Required(ErrorMessage = "Укажите адрес доставки")]
    [StringLength(250, ErrorMessage = "Максимальная длина — 250 символов")]
    public string Address { get; set; } = string.Empty;

    /// <summary>
    /// Преобразовать форму в DTO запроса
    /// </summary>
    public CustomerCreateUpdateDto ToDto()
    {
        return new CustomerCreateUpdateDto
        {
            FullName = FullName.Trim(),
            PhoneNumber = PhoneNumber.Trim(),
            Address = Address.Trim()
        };
    }
}

/// <summary>
/// Модель формы создания и редактирования курьера
/// </summary>
public class CourierFormModel
{
    /// <summary>
    /// ФИО курьера
    /// </summary>
    [Required(ErrorMessage = "Укажите ФИО курьера")]
    [StringLength(150, ErrorMessage = "Максимальная длина — 150 символов")]
    public string FullName { get; set; } = string.Empty;

    /// <summary>
    /// Номер телефона курьера
    /// </summary>
    [Required(ErrorMessage = "Укажите номер телефона")]
    [StringLength(30, ErrorMessage = "Максимальная длина — 30 символов")]
    public string PhoneNumber { get; set; } = string.Empty;

    /// <summary>
    /// Способ передвижения курьера
    /// </summary>
    public TransportType Transport { get; set; } = TransportType.Bicycle;

    /// <summary>
    /// Преобразовать форму в DTO запроса
    /// </summary>
    public CourierCreateUpdateDto ToDto()
    {
        return new CourierCreateUpdateDto
        {
            FullName = FullName.Trim(),
            PhoneNumber = PhoneNumber.Trim(),
            Transport = Transport
        };
    }
}

/// <summary>
/// Модель формы создания и редактирования заказа
/// </summary>
public class OrderFormModel
{
    /// <summary>
    /// Идентификатор клиента
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "Выберите клиента")]
    public int CustomerId { get; set; }

    /// <summary>
    /// Идентификатор ресторана
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "Выберите ресторан")]
    public int RestaurantId { get; set; }

    /// <summary>
    /// Идентификатор курьера
    /// </summary>
    public int? CourierId { get; set; }

    /// <summary>
    /// Дата и время оформления заказа
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    /// <summary>
    /// Дата и время доставки заказа
    /// </summary>
    public DateTime? DeliveredAt { get; set; }

    /// <summary>
    /// Адрес доставки
    /// </summary>
    [Required(ErrorMessage = "Укажите адрес доставки")]
    [StringLength(250, ErrorMessage = "Максимальная длина — 250 символов")]
    public string DeliveryAddress { get; set; } = string.Empty;

    /// <summary>
    /// Статус заказа
    /// </summary>
    public OrderStatus Status { get; set; } = OrderStatus.Created;

    /// <summary>
    /// Способ оплаты
    /// </summary>
    public PaymentMethod PaymentMethod { get; set; } = PaymentMethod.Card;

    /// <summary>
    /// Стоимость доставки
    /// </summary>
    [Range(0, 10000, ErrorMessage = "Стоимость доставки не может быть отрицательной")]
    public decimal DeliveryFee { get; set; } = 150;

    /// <summary>
    /// Преобразовать форму в DTO запроса
    /// </summary>
    public OrderCreateUpdateDto ToDto()
    {
        return new OrderCreateUpdateDto
        {
            CustomerId = CustomerId,
            RestaurantId = RestaurantId,
            CourierId = CourierId,
            CreatedAt = CreatedAt,
            DeliveredAt = DeliveredAt,
            DeliveryAddress = DeliveryAddress.Trim(),
            Status = Status,
            PaymentMethod = PaymentMethod,
            DeliveryFee = DeliveryFee
        };
    }
}

/// <summary>
/// Модель формы добавления позиции в заказ
/// </summary>
public class OrderItemFormModel
{
    /// <summary>
    /// Идентификатор блюда
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "Выберите блюдо")]
    public int DishId { get; set; }

    /// <summary>
    /// Количество порций блюда
    /// </summary>
    [Range(1, 100, ErrorMessage = "Количество должно быть от 1 до 100")]
    public int Quantity { get; set; } = 1;
}
