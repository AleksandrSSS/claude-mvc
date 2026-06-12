namespace ServiceOrderingSystem.Data.Entities;

/// <summary>
/// Сутність клієнта (замовника)
/// </summary>
public class Customer
{
    /// <summary>
    /// Унікальний ідентифікатор клієнта
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// ID користувача ASP.NET Identity
    /// </summary>
    public string UserId { get; set; } = string.Empty;

    /// <summary>
    /// Ім'я клієнта
    /// </summary>
    public string FirstName { get; set; } = string.Empty;

    /// <summary>
    /// Прізвище клієнта
    /// </summary>
    public string LastName { get; set; } = string.Empty;

    /// <summary>
    /// Email клієнта
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Номер телефону
    /// </summary>
    public string Phone { get; set; } = string.Empty;

    /// <summary>
    /// Адреса доставки
    /// </summary>
    public string Address { get; set; } = string.Empty;

    /// <summary>
    /// Місто
    /// </summary>
    public string City { get; set; } = string.Empty;

    /// <summary>
    /// Поштовий індекс
    /// </summary>
    public string PostalCode { get; set; } = string.Empty;

    /// <summary>
    /// Дата реєстрації
    /// </summary>
    public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;

    // Навігаційні властивості
    /// <summary>
    /// Колекція замовлень клієнта
    /// </summary>
    public ICollection<Order> Orders { get; set; } = new List<Order>();

    // Допоміжні властивості
    /// <summary>
    /// Отримати повне ім'я
    /// </summary>
    public string FullName => $"{FirstName} {LastName}";
}
