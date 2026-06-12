namespace ServiceOrderingSystem.Data.Entities;

/// <summary>
/// Сутність категорії послуг
/// </summary>
public class ServiceCategory
{
    /// <summary>
    /// Унікальний ідентифікатор категорії
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Назва категорії
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Опис категорії
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Порядок відображення
    /// </summary>
    public int DisplayOrder { get; set; } = 0;

    /// <summary>
    /// Чи активна категорія
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Дата створення
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Навігаційні властивості
    /// <summary>
    /// Колекція послуг у цій категорії
    /// </summary>
    public ICollection<Service> Services { get; set; } = new List<Service>();
}
