using System.ComponentModel.DataAnnotations;
using ServiceOrderingSystem.Common.Enums;
using ServiceOrderingSystem.Services.DTOs;

namespace ServiceOrderingSystem.Web.Models;

// ─── Catalog ─────────────────────────────────────────────────────────────────

public class CatalogViewModel
{
    public IEnumerable<ServiceDto> Services { get; set; } = Enumerable.Empty<ServiceDto>();
    public IEnumerable<ServiceCategoryDto> Categories { get; set; } = Enumerable.Empty<ServiceCategoryDto>();
    public int? SelectedCategoryId { get; set; }
    public string? SearchTerm { get; set; }
}

public class ServiceDetailsViewModel
{
    public ServiceWithOptionsDto Service { get; set; } = null!;
    public int Quantity { get; set; } = 1;
    public List<int> SelectedOptionIds { get; set; } = new();
}

// ─── Cart ─────────────────────────────────────────────────────────────────────

public class AddToCartViewModel
{
    [Required] public int ServiceId { get; set; }
    [Range(1, 100)] public int Quantity { get; set; } = 1;
    public List<int> SelectedOptionIds { get; set; } = new();
}

// ─── Orders ──────────────────────────────────────────────────────────────────

public class CreateOrderViewModel
{
    [Required(ErrorMessage = "Оберіть дату")]
    [DataType(DataType.Date)]
    [Display(Name = "Дата виконання")]
    public DateTime RequestedDate { get; set; } = DateTime.Today.AddDays(1);

    [DataType(DataType.Time)]
    [Display(Name = "Час виконання")]
    public TimeSpan? RequestedTime { get; set; }

    [StringLength(1000)]
    [Display(Name = "Примітки")]
    public string Notes { get; set; } = "";

    // Дані клієнта (якщо профіль не заповнений)
    [Required(ErrorMessage = "Введіть ім'я")]
    [Display(Name = "Ім'я")] public string FirstName { get; set; } = "";

    [Required(ErrorMessage = "Введіть прізвище")]
    [Display(Name = "Прізвище")] public string LastName { get; set; } = "";

    [Required(ErrorMessage = "Введіть телефон")]
    [Phone] [Display(Name = "Телефон")] public string Phone { get; set; } = "";

    [Required(ErrorMessage = "Введіть адресу")]
    [Display(Name = "Адреса")] public string Address { get; set; } = "";

    [Required(ErrorMessage = "Введіть місто")]
    [Display(Name = "Місто")] public string City { get; set; } = "";
}

// ─── Auth ────────────────────────────────────────────────────────────────────

public class LoginViewModel
{
    [Required] [EmailAddress] [Display(Name = "Email")] public string Email { get; set; } = "";
    [Required] [DataType(DataType.Password)] [Display(Name = "Пароль")] public string Password { get; set; } = "";
    [Display(Name = "Запам'ятати мене")] public bool RememberMe { get; set; }
}

public class RegisterViewModel
{
    [Required] [Display(Name = "Ім'я")] public string FirstName { get; set; } = "";
    [Required] [Display(Name = "Прізвище")] public string LastName { get; set; } = "";
    [Required] [EmailAddress] [Display(Name = "Email")] public string Email { get; set; } = "";
    [Required] [Phone] [Display(Name = "Телефон")] public string Phone { get; set; } = "";

    [Required]
    [StringLength(100, MinimumLength = 8)]
    [DataType(DataType.Password)]
    [Display(Name = "Пароль")] public string Password { get; set; } = "";

    [DataType(DataType.Password)]
    [Compare("Password", ErrorMessage = "Паролі не збігаються")]
    [Display(Name = "Підтвердіть пароль")] public string ConfirmPassword { get; set; } = "";
}

// ─── Dashboard ────────────────────────────────────────────────────────────────

public class DashboardViewModel
{
    public int TotalOrders { get; set; }
    public int PendingOrders { get; set; }
    public int InProgressOrders { get; set; }
    public int CompletedOrders { get; set; }
    public decimal TotalRevenue { get; set; }
    public decimal AverageOrderValue { get; set; }
    public IEnumerable<OrderDto> RecentOrders { get; set; } = Enumerable.Empty<OrderDto>();
}

// ─── Admin Orders ─────────────────────────────────────────────────────────────

public class OrderListViewModel
{
    public IEnumerable<OrderDto> Orders { get; set; } = Enumerable.Empty<OrderDto>();
    public OrderStatus? FilterStatus { get; set; }
    public int TotalCount { get; set; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
}

public class AssignOrderViewModel
{
    [Required] public int OrderId { get; set; }
    [Required] public string UserId { get; set; } = "";
    public IEnumerable<UserSelectItem> Executors { get; set; } = Enumerable.Empty<UserSelectItem>();
}

public class UserSelectItem
{
    public string Id { get; set; } = "";
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
}

// ─── Admin Services ───────────────────────────────────────────────────────────

public class ServiceFormViewModel
{
    public int? Id { get; set; }

    [Required(ErrorMessage = "Введіть назву")]
    [StringLength(200)] [Display(Name = "Назва")] public string Name { get; set; } = "";

    [StringLength(2000)] [Display(Name = "Опис")] public string Description { get; set; } = "";

    [Required] [Range(0.01, 999999)] [Display(Name = "Базова ціна")] public decimal BasePrice { get; set; }

    [Required] [Display(Name = "Категорія")] public int CategoryId { get; set; }
    [Display(Name = "Активна")] public bool IsActive { get; set; } = true;

    public IEnumerable<ServiceCategoryDto> Categories { get; set; } = Enumerable.Empty<ServiceCategoryDto>();
}

// ─── Error ────────────────────────────────────────────────────────────────────

public class ErrorViewModel
{
    public string? RequestId { get; set; }
    public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    public string? Message { get; set; }
}
