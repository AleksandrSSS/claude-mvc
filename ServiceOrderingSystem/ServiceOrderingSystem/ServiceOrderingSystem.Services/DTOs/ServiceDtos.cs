using ServiceOrderingSystem.Common.Enums;

namespace ServiceOrderingSystem.Services.DTOs;

// ===== Order DTOs =====

/// <summary>
/// DTO для читання замовлення
/// </summary>
public class OrderDto
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public decimal TotalPrice { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TaxAmount { get; set; }
    public OrderStatus Status { get; set; }
    public PaymentStatus PaymentStatus { get; set; }
    public DateTime RequestedDate { get; set; }
    public TimeSpan? RequestedTime { get; set; }
    public string Notes { get; set; } = string.Empty;
    public string? AssignedToUserId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public ICollection<OrderItemDto> Items { get; set; } = new List<OrderItemDto>();
}

/// <summary>
/// DTO для створення замовлення
/// </summary>
public class CreateOrderDto
{
    public int CustomerId { get; set; }
    public DateTime RequestedDate { get; set; }
    public TimeSpan? RequestedTime { get; set; }
    public string Notes { get; set; } = string.Empty;
    public ICollection<CreateOrderItemDto> Items { get; set; } = new List<CreateOrderItemDto>();
    public decimal? DiscountPercent { get; set; }
}

/// <summary>
/// DTO для товару в замовленні
/// </summary>
public class OrderItemDto
{
    public int Id { get; set; }
    public int ServiceId { get; set; }
    public string ServiceName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalPrice { get; set; }
    public string? SelectedOptions { get; set; }
}

/// <summary>
/// DTO для створення товару в замовленні
/// </summary>
public class CreateOrderItemDto
{
    public int ServiceId { get; set; }
    public int Quantity { get; set; } = 1;
    public List<int> SelectedOptionIds { get; set; } = new List<int>();
}

/// <summary>
/// DTO для статистики замовлень
/// </summary>
public class OrderStatisticsDto
{
    public int TotalOrders { get; set; }
    public int CompletedOrders { get; set; }
    public int PendingOrders { get; set; }
    public decimal TotalRevenue { get; set; }
    public decimal AverageOrderValue { get; set; }
}

// ===== Service DTOs =====

/// <summary>
/// DTO для читання послуги
/// </summary>
public class ServiceDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal BasePrice { get; set; }
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}

/// <summary>
/// DTO для послуги з опціями
/// </summary>
public class ServiceWithOptionsDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal BasePrice { get; set; }
    public int CategoryId { get; set; }
    public ICollection<ServiceOptionDto> Options { get; set; } = new List<ServiceOptionDto>();
}

/// <summary>
/// DTO для створення послуги
/// </summary>
public class CreateServiceDto
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal BasePrice { get; set; }
    public int CategoryId { get; set; }
}

/// <summary>
/// DTO для оновлення послуги
/// </summary>
public class UpdateServiceDto
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal BasePrice { get; set; }
    public int CategoryId { get; set; }
    public bool IsActive { get; set; }
}

/// <summary>
/// DTO для опції послуги
/// </summary>
public class ServiceOptionDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal AdditionalPrice { get; set; }
    public bool IsActive { get; set; }
}

/// <summary>
/// DTO для категорії послуг
/// </summary>
public class ServiceCategoryDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int DisplayOrder { get; set; }
    public int ServiceCount { get; set; }
}

// ===== Customer DTOs =====

/// <summary>
/// DTO для клієнта
/// </summary>
public class CustomerDto
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string PostalCode { get; set; } = string.Empty;
    public string FullName => $"{FirstName} {LastName}";
}

/// <summary>
/// DTO для створення клієнта
/// </summary>
public class CreateCustomerDto
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string PostalCode { get; set; } = string.Empty;
}
