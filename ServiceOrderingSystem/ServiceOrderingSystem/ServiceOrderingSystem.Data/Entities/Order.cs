using ServiceOrderingSystem.Common.Enums;

namespace ServiceOrderingSystem.Data.Entities;

/// <summary>
/// Сутність замовлення
/// </summary>
public class Order
{
    /// <summary>
    /// Унікальний ідентифікатор замовлення
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// ID клієнта, який оформив замовлення
    /// </summary>
    public int CustomerId { get; set; }

    /// <summary>
    /// Підсумкова вартість замовлення
    /// </summary>
    public decimal TotalPrice { get; set; }

    /// <summary>
    /// Розмір знижки (якщо застосовується)
    /// </summary>
    public decimal DiscountAmount { get; set; }

    /// <summary>
    /// Сума податку
    /// </summary>
    public decimal TaxAmount { get; set; }

    /// <summary>
    /// Статус замовлення
    /// </summary>
    public OrderStatus Status { get; set; } = OrderStatus.Pending;

    /// <summary>
    /// Статус платежу
    /// </summary>
    public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Pending;

    /// <summary>
    /// Дата, на яку запитана послуга
    /// </summary>
    public DateTime RequestedDate { get; set; }

    /// <summary>
    /// Час, на який запитана послуга
    /// </summary>
    public TimeSpan? RequestedTime { get; set; }

    /// <summary>
    /// Нотатки/примітки до замовлення
    /// </summary>
    public string Notes { get; set; } = string.Empty;

    /// <summary>
    /// ID виконавця (якщо призначений)
    /// </summary>
    public string? AssignedToUserId { get; set; }

    /// <summary>
    /// Дата створення замовлення
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Дата завершення замовлення
    /// </summary>
    public DateTime? CompletedAt { get; set; }

    /// <summary>
    /// Дата останнього оновлення
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    // Навігаційні властивості
    /// <summary>
    /// Клієнт, який оформив замовлення
    /// </summary>
    public Customer? Customer { get; set; }

    /// <summary>
    /// Колекція товарів/послуг у замовленні
    /// </summary>
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    // Допоміжні методи
    /// <summary>
    /// Отримати підсумкову суму (без податків)
    /// </summary>
    public decimal GetSubtotal() => OrderItems.Sum(oi => oi.TotalPrice);

    /// <summary>
    /// Отримати фінальну суму з урахуванням усіх платежів
    /// </summary>
    public decimal GetFinalTotal() => TotalPrice;

    /// <summary>
    /// Чи можна змінити статус замовлення
    /// </summary>
    public bool CanChangeStatus(OrderStatus newStatus)
    {
        return Status switch
        {
            OrderStatus.Draft => newStatus != OrderStatus.Cancelled,
            OrderStatus.Pending => newStatus is OrderStatus.InProgress or OrderStatus.Cancelled,
            OrderStatus.InProgress => newStatus is OrderStatus.ReadyForPickup or OrderStatus.Cancelled,
            OrderStatus.ReadyForPickup => newStatus == OrderStatus.Completed,
            OrderStatus.Completed => false,
            OrderStatus.Cancelled => false,
            _ => false
        };
    }
}
