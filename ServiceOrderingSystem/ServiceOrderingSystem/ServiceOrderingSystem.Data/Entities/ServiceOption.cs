namespace ServiceOrderingSystem.Data.Entities;

/// <summary>
/// Сутність опції послуги (додаткові опції, що впливають на ціну)
/// </summary>
public class ServiceOption
{
    /// <summary>
    /// Унікальний ідентифікатор опції
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// ID послуги, до якої належить опція
    /// </summary>
    public int ServiceId { get; set; }

    /// <summary>
    /// Назва опції (наприклад: "Термінова доставка")
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Опис опції
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Додаткова ціна за опцію
    /// </summary>
    public decimal AdditionalPrice { get; set; }

    /// <summary>
    /// Чи активна опція
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Дата створення
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Навігаційні властивості
    /// <summary>
    /// Послуга, до якої належить опція
    /// </summary>
    public Service? Service { get; set; }
}
