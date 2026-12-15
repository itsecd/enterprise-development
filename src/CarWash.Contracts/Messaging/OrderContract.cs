using System.ComponentModel.DataAnnotations;
using CarWash.Shared.Enums;

namespace CarWash.Contracts.Messaging;

/// <summary>
/// Контракт заказа: самодостаточное сообщение, которое генератор отправляет серверу через брокер.
/// Содержит данные клиента, автомобиля и услуги целиком, а не их ID,
/// так как генератор ничего не знает о базе данных сервера
/// </summary>
public class OrderContract
{
    /// <summary>
    /// ФИО клиента
    /// </summary>
    [Required]
    [MaxLength(200)]
    public required string ClientFullName { get; set; }

    /// <summary>
    /// Номер телефона клиента
    /// </summary>
    [MaxLength(30)]
    public string? ClientPhone { get; set; }

    /// <summary>
    /// Государственный регистрационный номер автомобиля
    /// </summary>
    [Required]
    [MaxLength(9)]
    public required string LicensePlate { get; set; }

    /// <summary>
    /// Марка автомобиля
    /// </summary>
    [MaxLength(100)]
    public string? CarBrand { get; set; }

    /// <summary>
    /// Название услуги
    /// </summary>
    [Required]
    [MaxLength(200)]
    public required string ServiceName { get; set; }

    /// <summary>
    /// Категория автомобиля, для которого предназначена услуга
    /// </summary>
    public CarCategory ServiceCategory { get; set; }

    /// <summary>
    /// Стоимость услуги в рублях
    /// </summary>
    [Range(0, 1_000_000)]
    public decimal ServicePrice { get; set; }

    /// <summary>
    /// Продолжительность услуги в минутах
    /// </summary>
    [Range(1, 1440)]
    public int ServiceDurationMinutes { get; set; }

    /// <summary>
    /// Дата и время начала обслуживания
    /// </summary>
    public DateTime StartTime { get; set; }

    /// <summary>
    /// Номер бокса мойки
    /// </summary>
    [Range(1, 100)]
    public int BoxNumber { get; set; }
}
