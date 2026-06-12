namespace ServiceOrderingSystem.Common.Exceptions;

/// <summary>
/// Базовое исключение приложения
/// </summary>
public class ApplicationException : Exception
{
    public ApplicationException(string message) : base(message) { }
    public ApplicationException(string message, Exception innerException) : base(message, innerException) { }
}

/// <summary>
/// Исключение для сущности не найдена
/// </summary>
public class EntityNotFoundException : ApplicationException
{
    public string? EntityType { get; set; }
    public object? EntityId { get; set; }

    public EntityNotFoundException(string message) : base(message) { }

    public EntityNotFoundException(string entityType, object entityId)
        : base($"Сущность {entityType} с ID {entityId} не найдена")
    {
        EntityType = entityType;
        EntityId = entityId;
    }
}

/// <summary>
/// Исключение для заказа не найден
/// </summary>
public class OrderNotFoundException : EntityNotFoundException
{
    public OrderNotFoundException(int orderId) 
        : base("Order", orderId) { }
}

/// <summary>
/// Исключение для услуги не найдена
/// </summary>
public class ServiceNotFoundException : EntityNotFoundException
{
    public ServiceNotFoundException(int serviceId)
        : base("Service", serviceId) { }
}

/// <summary>
/// Исключение для клиента не найден
/// </summary>
public class CustomerNotFoundException : EntityNotFoundException
{
    public CustomerNotFoundException(int customerId)
        : base("Customer", customerId) { }
}

/// <summary>
/// Исключение для неудачной операции
/// </summary>
public class OperationFailedException : ApplicationException
{
    public OperationFailedException(string message) : base(message) { }
    public OperationFailedException(string message, Exception innerException) 
        : base(message, innerException) { }
}

/// <summary>
/// Исключение для неудачной оплаты
/// </summary>
public class PaymentFailedException : OperationFailedException
{
    public int OrderId { get; set; }

    public PaymentFailedException(int orderId, string message)
        : base($"Платеж для заказа {orderId} не удался: {message}")
    {
        OrderId = orderId;
    }
}

/// <summary>
/// Исключение для недопустимой операции
/// </summary>
public class InvalidOperationException : ApplicationException
{
    public InvalidOperationException(string message) : base(message) { }
}

/// <summary>
/// Исключение для недопустимого статуса заказа
/// </summary>
public class InvalidOrderStatusException : InvalidOperationException
{
    public InvalidOrderStatusException(string currentStatus, string attemptedStatus)
        : base($"Невозможно изменить статус заказа с '{currentStatus}' на '{attemptedStatus}'") { }
}

/// <summary>
/// Исключение для недопустимых данных
/// </summary>
public class ValidationException : ApplicationException
{
    public Dictionary<string, string[]>? Errors { get; set; }

    public ValidationException(string message) : base(message) { }

    public ValidationException(Dictionary<string, string[]> errors)
        : base("Ошибка валидации данных")
    {
        Errors = errors;
    }
}

/// <summary>
/// Исключение для бизнес-логики
/// </summary>
public class BusinessLogicException : ApplicationException
{
    public BusinessLogicException(string message) : base(message) { }
}

/// <summary>
/// Исключение для недостаточных средств
/// </summary>
public class InsufficientFundsException : BusinessLogicException
{
    public decimal RequiredAmount { get; set; }
    public decimal AvailableAmount { get; set; }

    public InsufficientFundsException(decimal required, decimal available)
        : base($"Недостаточно средств. Требуется: {required}, Доступно: {available}")
    {
        RequiredAmount = required;
        AvailableAmount = available;
    }
}

/// <summary>
/// Исключение для недоступной услуги
/// </summary>
public class ServiceUnavailableException : BusinessLogicException
{
    public int ServiceId { get; set; }
    public DateTime RequestedDate { get; set; }

    public ServiceUnavailableException(int serviceId, DateTime requestedDate)
        : base($"Услуга {serviceId} недоступна на дату {requestedDate:dd.MM.yyyy}")
    {
        ServiceId = serviceId;
        RequestedDate = requestedDate;
    }
}
