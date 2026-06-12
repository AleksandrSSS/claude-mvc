namespace ServiceOrderingSystem.Common.Enums;

/// <summary>
/// Статуси замовлення
/// </summary>
public enum OrderStatus
{
    /// <summary>Чернетка</summary>
    Draft = 0,
    
    /// <summary>Очікує обробки</summary>
    Pending = 1,
    
    /// <summary>В обробці</summary>
    InProgress = 2,
    
    /// <summary>Готове до отримання</summary>
    ReadyForPickup = 3,
    
    /// <summary>Завершено</summary>
    Completed = 4,
    
    /// <summary>Скасовано</summary>
    Cancelled = 5
}

/// <summary>
/// Статуси платежів
/// </summary>
public enum PaymentStatus
{
    /// <summary>Очікує оплати</summary>
    Pending = 0,
    
    /// <summary>Оплачено</summary>
    Paid = 1,
    
    /// <summary>Повернено</summary>
    Refunded = 2
}

/// <summary>
/// Категорії послуг
/// </summary>
public enum ServiceCategoryEnum
{
    /// <summary>Товари</summary>
    Products = 1,
    
    /// <summary>Доставка</summary>
    Delivery = 2,
    
    /// <summary>Встановлення</summary>
    Installation = 3,
    
    /// <summary>Обслуговування</summary>
    Maintenance = 4
}
