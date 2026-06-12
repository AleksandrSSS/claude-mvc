namespace ServiceOrderingSystem.Data.Entities;

/// <summary>
/// Сутність товару/послуги у замовленні
/// </summary>
public class OrderItem
{
    /// <summary>
    /// Унікальний ідентифікатор товару в замовленні
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// ID замовлення
    /// </summary>
    public int OrderId { get; set; }

    /// <summary>
    /// ID послуги
    /// </summary>
    public int ServiceId { get; set; }

    /// <summary>
    /// Кількість
    /// </summary>
    public int Quantity { get; set; } = 1;

    /// <summary>
    /// Ціна за одиницю (зафіксована на момент замовлення)
    /// </summary>
    public decimal UnitPrice { get; set; }

    /// <summary>
    /// Загальна ціна (Quantity * UnitPrice)
    /// </summary>
    public decimal TotalPrice { get; set; }

    /// <summary>
    /// Обрані опції у JSON форматі
    /// </summary>
    public string? SelectedOptions { get; set; }

    // Навігаційні властивості
    /// <summary>
    /// Замовлення, до якого входить цей товар
    /// </summary>
    public Order? Order { get; set; }

    /// <summary>
    /// Послуга
    /// </summary>
    public Service? Service { get; set; }

    // Допоміжні методи
    /// <summary>
    /// Оновити ціни на основі поточної кількості
    /// </summary>
    public void UpdatePrice()
    {
        TotalPrice = Quantity * UnitPrice;
    }
}
