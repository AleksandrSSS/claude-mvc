namespace ServiceOrderingSystem.Common.Constants;

/// <summary>
/// Константи статусів замовлень
/// </summary>
public static class OrderStatusConstants
{
    public const string Draft = "Чернетка";
    public const string Pending = "Очікує обробки";
    public const string InProgress = "В обробці";
    public const string ReadyForPickup = "Готове до отримання";
    public const string Completed = "Завершено";
    public const string Cancelled = "Скасовано";
}

/// <summary>
/// Константи для повідомлень про помилки
/// </summary>
public static class ErrorMessages
{
    public const string OrderNotFound = "Замовлення не знайдено";
    public const string ServiceNotFound = "Послугу не знайдено";
    public const string CustomerNotFound = "Клієнта не знайдено";
    public const string InvalidOrderStatus = "Недопустимий статус замовлення";
    public const string InsufficientFunds = "Недостатньо коштів";
    public const string ServiceUnavailable = "Послуга недоступна на обрану дату";
    public const string InvalidQuantity = "Недопустима кількість";
    public const string EmptyCart = "Кошик порожній";
}

/// <summary>
/// Константи для валідації
/// </summary>
public static class ValidationConstants
{
    public const int MinOrderQuantity = 1;
    public const int MaxOrderQuantity = 1000;
    public const decimal MinServicePrice = 0.01m;
    public const int MinPasswordLength = 8;
    public const int MaxServiceNameLength = 200;
    public const int MaxServiceDescriptionLength = 2000;
    public const int MaxOrderNotesLength = 1000;
}

/// <summary>
/// Константи для податків та комісій
/// </summary>
public static class PricingConstants
{
    public const decimal DefaultTaxRate = 0.20m; // 20% ПДВ
    public const decimal DeliveryBaseFee = 80m;
    public const decimal ExpressDeliveryMultiplier = 1.5m;
}

/// <summary>
/// Константи для кешування
/// </summary>
public static class CacheConstants
{
    public const int CatalogCacheDurationMinutes = 30;
    public const int ServicesCacheDurationMinutes = 60;
    public const int UserOrdersCacheDurationMinutes = 15;
    public const string ServicesCacheKey = "services_all";
    public const string CategoriesCacheKey = "categories_all";
}

/// <summary>
/// Константи для пагінації
/// </summary>
public static class PaginationConstants
{
    public const int DefaultPageSize = 10;
    public const int MaxPageSize = 100;
    public const int DefaultPageNumber = 1;
}
