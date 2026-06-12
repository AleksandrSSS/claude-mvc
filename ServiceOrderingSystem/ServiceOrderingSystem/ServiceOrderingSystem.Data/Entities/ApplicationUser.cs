using Microsoft.AspNetCore.Identity;

namespace ServiceOrderingSystem.Data.Entities;

/// <summary>
/// Розширений клас користувача для ASP.NET Identity
/// </summary>
public class ApplicationUser : IdentityUser
{
    /// <summary>
    /// Повне ім'я користувача
    /// </summary>
    public string FullName { get; set; } = string.Empty;

    /// <summary>
    /// Дата створення акаунту
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Дата останнього входу
    /// </summary>
    public DateTime? LastLoginAt { get; set; }

    /// <summary>
    /// Чи активний акаунт
    /// </summary>
    public bool IsActive { get; set; } = true;

    // Навігаційні властивості
    /// <summary>
    /// Замовлення, призначені цьому користувачу (якщо він виконавець)
    /// </summary>
    public ICollection<Order> AssignedOrders { get; set; } = new List<Order>();
}
