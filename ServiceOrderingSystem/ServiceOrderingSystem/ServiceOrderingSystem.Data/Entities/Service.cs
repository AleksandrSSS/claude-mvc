namespace ServiceOrderingSystem.Data.Entities;

/// <summary>
/// Сутність послуги
/// </summary>
public class Service
{
    /// <summary>
    /// Унікальний ідентифікатор послуги
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Назва послуги
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Опис послуги
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Базова ціна послуги
    /// </summary>
    public decimal BasePrice { get; set; }

    /// <summary>
    /// ID категорії послуги
    /// </summary>
    public int CategoryId { get; set; }

    /// <summary>
    /// Навігаційна властивість категорії
    /// </summary>
    public ServiceCategory? Category { get; set; }

    /// <summary>
    /// Чи активна послуга
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Дата створення
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Дата останнього оновлення
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    // Навігаційні властивості
    /// <summary>
    /// Колекція товарів у замовленнях
    /// </summary>
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    /// <summary>
    /// Колекція опцій послуги
    /// </summary>
    public ICollection<ServiceOption> Options { get; set; } = new List<ServiceOption>();
}
