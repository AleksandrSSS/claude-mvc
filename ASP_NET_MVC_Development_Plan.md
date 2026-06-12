# План разработки ASP.NET Core MVC приложения
## Система управления заказами услуг с PostgreSQL

---

## 1. ОБЗОР ПРОЕКТА

### Цель
Разработать веб-приложение для управления заказами услуг с возможностью:
- Каталога услуг и товаров
- Оформления заказов с калькуляцией стоимости
- Управления статусами заказов
- Администрирования и назначения исполнителей

### Стек технологий
- **Backend**: ASP.NET Core 7.0+ MVC
- **БД**: PostgreSQL 12+
- **ORM**: Entity Framework Core
- **Frontend**: Razor Pages, HTML5, CSS3, Bootstrap 5, JavaScript
- **Аутентификация**: ASP.NET Identity
- **Дополнительно**: Automapper, Serilog, Fluent Validation

---

## 2. АРХИТЕКТУРА И СТРУКТУРА ПРОЕКТА

```
ServiceOrderingSystem/
│
├── ServiceOrderingSystem.Web/          # ASP.NET Core MVC приложение
│   ├── Controllers/
│   │   ├── HomeController.cs
│   │   ├── CatalogController.cs
│   │   ├── OrdersController.cs
│   │   ├── CartController.cs
│   │   ├── DashboardController.cs
│   │   └── AdminController.cs
│   │
│   ├── Models/                         # ViewModels и DisplayModels
│   │   ├── ViewModels/
│   │   │   ├── ServiceViewModel.cs
│   │   │   ├── OrderViewModel.cs
│   │   │   ├── CartViewModel.cs
│   │   │   └── DashboardViewModel.cs
│   │   │
│   │   └── DTOs/
│   │       ├── CreateOrderDto.cs
│   │       ├── UpdateOrderStatusDto.cs
│   │       └── CartItemDto.cs
│   │
│   ├── Views/
│   │   ├── Home/
│   │   ├── Catalog/
│   │   │   ├── Index.cshtml
│   │   │   └── Details.cshtml
│   │   ├── Orders/
│   │   │   ├── Index.cshtml
│   │   │   ├── Create.cshtml
│   │   │   └── Details.cshtml
│   │   ├── Cart/
│   │   ├── Dashboard/
│   │   ├── Admin/
│   │   └── Shared/
│   │       └── _Layout.cshtml
│   │
│   ├── wwwroot/                        # Статические файлы
│   │   ├── css/
│   │   ├── js/
│   │   └── images/
│   │
│   └── appsettings.json
│
├── ServiceOrderingSystem.Data/         # EF Core контекст и миграции
│   ├── Entities/
│   │   ├── Service.cs
│   │   ├── Category.cs
│   │   ├── Order.cs
│   │   ├── OrderItem.cs
│   │   ├── Customer.cs
│   │   ├── ApplicationUser.cs
│   │   └── ServiceOption.cs
│   │
│   ├── Configurations/                 # Entity configurations
│   │   ├── ServiceConfiguration.cs
│   │   ├── OrderConfiguration.cs
│   │   └── CustomerConfiguration.cs
│   │
│   ├── Migrations/
│   │
│   └── ApplicationDbContext.cs
│
├── ServiceOrderingSystem.Services/     # Бизнес-логика
│   ├── Interfaces/
│   │   ├── IServiceService.cs
│   │   ├── IOrderService.cs
│   │   ├── ICalculationService.cs
│   │   ├── IPaymentService.cs
│   │   └── ICartService.cs
│   │
│   ├── Implementations/
│   │   ├── ServiceService.cs
│   │   ├── OrderService.cs
│   │   ├── CalculationService.cs
│   │   ├── PaymentService.cs
│   │   └── CartService.cs
│   │
│   └── Helpers/
│       └── PricingCalculator.cs
│
├── ServiceOrderingSystem.Common/       # Общие классы и утилиты
│   ├── Constants/
│   │   └── OrderStatusConstants.cs
│   │
│   ├── Enums/
│   │   ├── OrderStatus.cs
│   │   ├── ServiceCategory.cs
│   │   └── PaymentStatus.cs
│   │
│   └── Exceptions/
│       └── CustomExceptions.cs

```

---

## 3. МОДЕЛИ ДАННЫХ (Entity Framework)

### Service (Услуга)
```csharp
public class Service
{
    public int Id { get; set; }
    public string Name { get; set; }              // Название услуги
    public string Description { get; set; }
    public decimal BasePrice { get; set; }        // Базовая цена
    public int CategoryId { get; set; }
    public ServiceCategory Category { get; set; }
    
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    
    public ICollection<OrderItem> OrderItems { get; set; }
    public ICollection<ServiceOption> Options { get; set; }
}
```

### ServiceOption (Опция услуги)
```csharp
public class ServiceOption
{
    public int Id { get; set; }
    public int ServiceId { get; set; }
    public string Name { get; set; }              // Например: "Срочная доставка"
    public decimal AdditionalPrice { get; set; }
    public Service Service { get; set; }
}
```

### Category (Категория)
```csharp
public class ServiceCategory
{
    public int Id { get; set; }
    public string Name { get; set; }              // "Товары", "Доставка", и т.д.
    public string Description { get; set; }
    
    public ICollection<Service> Services { get; set; }
}
```

### Customer (Заказчик)
```csharp
public class Customer
{
    public int Id { get; set; }
    public string UserId { get; set; }            // FK на ApplicationUser
    
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
    public string Address { get; set; }
    public string City { get; set; }
    public string PostalCode { get; set; }
    
    public ApplicationUser User { get; set; }
    public ICollection<Order> Orders { get; set; }
}
```

### Order (Заказ)
```csharp
public class Order
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public Customer Customer { get; set; }
    
    public decimal TotalPrice { get; set; }       // Итоговая стоимость
    public decimal DiscountAmount { get; set; }
    public OrderStatus Status { get; set; }       // В обработке, Завершен и т.д.
    public PaymentStatus PaymentStatus { get; set; }
    
    public DateTime RequestedDate { get; set; }   // Дата выполнения
    public DateTime RequestedTime { get; set; }   // Время выполнения
    public string Notes { get; set; }
    
    public int? AssignedToUserId { get; set; }    // Исполнитель (Administrator)
    public ApplicationUser AssignedUser { get; set; }
    
    public DateTime CreatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    
    public ICollection<OrderItem> OrderItems { get; set; }
}
```

### OrderItem (Товар в заказе)
```csharp
public class OrderItem
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public int ServiceId { get; set; }
    
    public Order Order { get; set; }
    public Service Service { get; set; }
    
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }        // Цена в момент заказа
    public decimal TotalPrice { get; set; }       // Quantity * UnitPrice
    
    public string SelectedOptions { get; set; }   // JSON с выбранными опциями
}
```

---

## 4. ПЕРЕЧЕНЬ ENUM (Перечисления)

### OrderStatus
```csharp
public enum OrderStatus
{
    Draft = 0,              // Черновик
    Pending = 1,            // Ожидает обработки
    InProgress = 2,         // В обработке
    ReadyForPickup = 3,     // Готов к получению
    Completed = 4,          // Завершен
    Cancelled = 5           // Отменен
}
```

### PaymentStatus
```csharp
public enum PaymentStatus
{
    Pending = 0,            // Ожидает оплаты
    Paid = 1,               // Оплачено
    Refunded = 2            // Возвращено
}
```

### ServiceCategory
```csharp
public enum ServiceCategory
{
    Products = 1,           // Товары
    Delivery = 2,           // Доставка
    Installation = 3,       // Установка
    Maintenance = 4         // Обслуживание
}
```

---

## 5. КЛЮЧЕВЫЕ СЕРВИСЫ (Business Logic)

### IOrderService - Управление заказами
```csharp
public interface IOrderService
{
    Task<OrderViewModel> GetOrderAsync(int orderId);
    Task<IEnumerable<OrderViewModel>> GetCustomerOrdersAsync(int customerId);
    Task<IEnumerable<OrderViewModel>> GetAllOrdersAsync(OrderStatus? status = null);
    
    Task<int> CreateOrderAsync(CreateOrderDto dto);
    Task UpdateOrderStatusAsync(int orderId, OrderStatus status);
    Task AssignOrderToUserAsync(int orderId, string userId);
    Task CancelOrderAsync(int orderId);
    
    Task<bool> CheckServiceAvailabilityAsync(int serviceId, DateTime requestedDate);
}
```

### ICalculationService - Калькуляция стоимости
```csharp
public interface ICalculationService
{
    decimal CalculateOrderTotal(Order order);
    decimal CalculateServiceCost(Service service, List<ServiceOption> selectedOptions);
    decimal ApplyDiscount(decimal basePrice, decimal discountPercent);
    decimal CalculateTaxes(decimal subtotal);
}
```

### ICartService - Управление корзиной
```csharp
public interface ICartService
{
    Task<CartViewModel> GetCartAsync();
    Task AddItemAsync(int serviceId, List<int> selectedOptionIds);
    Task RemoveItemAsync(int cartItemId);
    Task ClearCartAsync();
    Task<decimal> GetCartTotalAsync();
}
```

### IPaymentService - Обработка платежей
```csharp
public interface IPaymentService
{
    Task<bool> ProcessPaymentAsync(int orderId, decimal amount);
    Task<bool> RefundPaymentAsync(int orderId);
    Task<PaymentStatus> GetPaymentStatusAsync(int orderId);
}
```

---

## 6. ОСНОВНЫЕ ЭКРАНЫ И КОНТРОЛЛЕРЫ

### HomeController
- **GET /**: Главная страница
- **GET /about**: О приложении
- **GET /contact**: Контакты

### CatalogController
- **GET /catalog**: Просмотр всех услуг с фильтрацией по категориям
- **GET /catalog/{id}**: Детали услуги
- **POST /catalog/filter**: Фильтрация по критериям

### CartController
- **GET /cart**: Просмотр корзины
- **POST /cart/add**: Добавление услуги в корзину
- **POST /cart/remove**: Удаление из корзины
- **POST /cart/clear**: Очистка корзины

### OrdersController (Клиент)
- **GET /orders**: Список заказов клиента
- **GET /orders/{id}**: Детали заказа
- **POST /orders/create**: Создание нового заказа
- **POST /orders/{id}/cancel**: Отмена заказа

### DashboardController (Администратор)
- **GET /dashboard**: Статистика и обзор
- **GET /dashboard/orders**: Список всех заказов
- **POST /dashboard/orders/{id}/assign**: Назначение исполнителя
- **POST /dashboard/orders/{id}/status**: Изменение статуса заказа

### AdminController
- **GET /admin/services**: Управление услугами
- **POST /admin/services/create**: Добавление новой услуги
- **POST /admin/services/{id}/edit**: Редактирование услуги
- **POST /admin/services/{id}/delete**: Удаление услуги

---

## 7. ЭТАПЫ РАЗРАБОТКИ (TIMELINE)

### Фаза 1: Подготовка и инфраструктура (1 неделя)
- [ ] Создание решения (Solution)
- [ ] Настройка PostgreSQL и строка подключения
- [ ] Создание структуры проекта
- [ ] Установка NuGet пакетов (EF Core, Identity, Automapper, Serilog)
- [ ] Настройка Dependency Injection в Program.cs

### Фаза 2: Модели данных и БД (1 неделя)
- [ ] Создание всех Entity классов
- [ ] Конфигурация Entity Framework
- [ ] Создание первой миграции
- [ ] Применение миграции и проверка структуры БД
- [ ] Seeding начальных данных (категории, услуги)

### Фаза 3: Аутентификация и авторизация (3-4 дня)
- [ ] Настройка ASP.NET Identity
- [ ] Миграция для Identity таблиц
- [ ] Страницы регистрации и входа
- [ ] Роли пользователей (Customer, Administrator, Executor)
- [ ] Реализация Claims и policies для авторизации

### Фаза 4: Каталог услуг (4-5 дней)
- [ ] ServiceService реализация
- [ ] Страница каталога с фильтрацией
- [ ] Деталь услуги с опциями
- [ ] Поиск по названию и категориям
- [ ] Тестирование фильтрации

### Фаза 5: Корзина и оформление (5-6 дней)
- [ ] CartService реализация
- [ ] Страница корзины с CRUD операциями
- [ ] CalculationService для цены
- [ ] Форма оформления заказа
- [ ] Валидация данных заказчика

### Фаза 6: Управление заказами (Клиент) (4-5 дней)
- [ ] OrderService реализация
- [ ] Список заказов клиента
- [ ] Детали заказа
- [ ] История статусов
- [ ] Отмена заказа

### Фаза 7: Админ панель (5-6 дней)
- [ ] Dashboard с статистикой
- [ ] Список всех заказов для администратора
- [ ] Назначение исполнителей
- [ ] Смена статусов заказов
- [ ] Управление услугами (CRUD)

### Фаза 8: Платежи и отчеты (4-5 дней)
- [ ] PaymentService реализация
- [ ] Интеграция платежной системы (опционально)
- [ ] Отчеты по заказам
- [ ] История платежей
- [ ] Email уведомления

### Фаза 9: Тестирование и оптимизация (3-4 дня)
- [ ] Unit тесты для сервисов
- [ ] Integration тесты
- [ ] Проверка производительности
- [ ] Оптимизация запросов к БД
- [ ] Проверка безопасности

### Фаза 10: Развертывание (2-3 дня)
- [ ] Подготовка production конфигурации
- [ ] Настройка логирования (Serilog)
- [ ] Развертывание на сервер
- [ ] Настройка SSL сертификата
- [ ] Мониторинг и первоначальная поддержка

---

## 8. ПРИМЕРЫ КОДА

### Program.cs - Dependency Injection Setup
```csharp
var builder = WebApplication.CreateBuilder(args);

// Добавляем EF Core
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Добавляем Identity
builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

// Добавляем Automapper
builder.Services.AddAutoMapper(typeof(MappingProfile));

// Регистрируем сервисы
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<ICalculationService, CalculationService>();
builder.Services.AddScoped<ICartService, CartService>();
builder.Services.AddScoped<IPaymentService, PaymentService>();
builder.Services.AddScoped<IServiceService, ServiceService>();

// Добавляем контроллеры и Razor Pages
builder.Services.AddControllersWithViews();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
```

### OrderService - Реализация
```csharp
public class OrderService : IOrderService
{
    private readonly ApplicationDbContext _context;
    private readonly ICalculationService _calculationService;
    private readonly IMapper _mapper;

    public OrderService(ApplicationDbContext context, 
                       ICalculationService calculationService,
                       IMapper mapper)
    {
        _context = context;
        _calculationService = calculationService;
        _mapper = mapper;
    }

    public async Task<int> CreateOrderAsync(CreateOrderDto dto)
    {
        var order = new Order
        {
            CustomerId = dto.CustomerId,
            RequestedDate = dto.RequestedDate,
            RequestedTime = dto.RequestedTime,
            Status = OrderStatus.Pending,
            PaymentStatus = PaymentStatus.Pending,
            Notes = dto.Notes,
            CreatedAt = DateTime.UtcNow
        };

        // Добавляем товары в заказ
        foreach (var item in dto.OrderItems)
        {
            var service = await _context.Services.FindAsync(item.ServiceId);
            var orderItem = new OrderItem
            {
                ServiceId = item.ServiceId,
                Quantity = item.Quantity,
                UnitPrice = service.BasePrice,
                SelectedOptions = item.SelectedOptions
            };
            order.OrderItems.Add(orderItem);
        }

        // Расчитываем итоговую стоимость
        order.TotalPrice = _calculationService.CalculateOrderTotal(order);

        _context.Orders.Add(order);
        await _context.SaveChangesAsync();

        return order.Id;
    }

    public async Task UpdateOrderStatusAsync(int orderId, OrderStatus status)
    {
        var order = await _context.Orders.FindAsync(orderId);
        if (order == null)
            throw new OrderNotFoundException($"Order {orderId} not found");

        order.Status = status;
        order.UpdatedAt = DateTime.UtcNow;

        if (status == OrderStatus.Completed)
            order.CompletedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
    }

    public async Task<bool> CheckServiceAvailabilityAsync(int serviceId, DateTime requestedDate)
    {
        var service = await _context.Services.FindAsync(serviceId);
        if (service == null)
            return false;

        // Логика проверки доступности (можно расширить)
        return service.IsActive && requestedDate >= DateTime.UtcNow.AddDays(1);
    }
}
```

### CalculationService - Расчет стоимости
```csharp
public class CalculationService : ICalculationService
{
    private const decimal TAX_RATE = 0.20m; // 20% налог

    public decimal CalculateOrderTotal(Order order)
    {
        decimal subtotal = 0;

        foreach (var item in order.OrderItems)
        {
            subtotal += item.Quantity * item.UnitPrice;
        }

        decimal tax = CalculateTaxes(subtotal);
        decimal total = subtotal + tax - order.DiscountAmount;

        return Math.Round(total, 2);
    }

    public decimal CalculateServiceCost(Service service, List<ServiceOption> selectedOptions)
    {
        decimal cost = service.BasePrice;

        if (selectedOptions != null && selectedOptions.Count > 0)
        {
            cost += selectedOptions.Sum(o => o.AdditionalPrice);
        }

        return cost;
    }

    public decimal ApplyDiscount(decimal basePrice, decimal discountPercent)
    {
        return basePrice * (1 - discountPercent / 100);
    }

    public decimal CalculateTaxes(decimal subtotal)
    {
        return subtotal * TAX_RATE;
    }
}
```

### OrdersController - Контроллер заказов
```csharp
[Authorize]
public class OrdersController : Controller
{
    private readonly IOrderService _orderService;
    private readonly IMapper _mapper;

    public OrdersController(IOrderService orderService, IMapper mapper)
    {
        _orderService = orderService;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var customerId = GetCurrentCustomerId();
        var orders = await _orderService.GetCustomerOrdersAsync(customerId);
        return View(orders);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Details(int id)
    {
        try
        {
            var order = await _orderService.GetOrderAsync(id);
            return View(order);
        }
        catch (OrderNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateOrderDto dto)
    {
        if (!ModelState.IsValid)
            return View("Create", dto);

        try
        {
            dto.CustomerId = GetCurrentCustomerId();
            var orderId = await _orderService.CreateOrderAsync(dto);
            return RedirectToAction(nameof(Details), new { id = orderId });
        }
        catch (Exception ex)
        {
            ModelState.AddModelError("", "Error creating order: " + ex.Message);
            return View("Create", dto);
        }
    }

    private int GetCurrentCustomerId()
    {
        // Получение ID текущего клиента из БД по UserId
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        // ... логика поиска в БД
        return 0; // placeholder
    }
}
```

---

## 9. СТРОКА ПОДКЛЮЧЕНИЯ (appsettings.json)

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=ServiceOrderingDb;Username=postgres;Password=yourpassword"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

---

## 10. МИГРАЦИИ (Entity Framework)

```bash
# Создание первой миграции
dotnet ef migrations add InitialCreate

# Применение миграции к БД
dotnet ef database update

# Добавление новой миграции при изменении моделей
dotnet ef migrations add AddOrderStatusColumn
```

---

## 11. ПРОВЕРОЧНЫЙ СПИСОК БЕЗОПАСНОСТИ

- [ ] Использование HTTPS везде
- [ ] Валидация всех входных данных (FluentValidation)
- [ ] Защита от SQL инъекций (EF Core автоматически)
- [ ] CSRF токены в формах
- [ ] Авторизация на уровне контроллеров и методов
- [ ] Хеширование паролей (ASP.NET Identity)
- [ ] Логирование подозрительной активности
- [ ] Rate limiting для API
- [ ] Шифрование чувствительных данных в БД

---

## 12. РЕКОМЕНДАЦИИ И BEST PRACTICES

1. **Repository Pattern**: Рассмотрите добавление слоя Repository для изоляции логики доступа к данным
2. **Unit of Work**: Используйте UoW паттерн для управления транзакциями
3. **Async/Await**: Используйте асинхронное программирование везде
4. **Logging**: Логируйте все критические операции с Serilog
5. **Error Handling**: Создайте custom middleware для обработки исключений
6. **Testing**: Напишите unit тесты с xUnit для всех сервисов
7. **Caching**: Кешируйте каталог услуг и данные, которые редко меняются
8. **Performance**: Используйте eager loading для избежания N+1 проблем

---

## 13. DOCKER КОНФИГУРАЦИЯ

### Dockerfile для ASP.NET Core приложения

Создайте файл `Dockerfile` в корне проекта:

```dockerfile
# Build stage
FROM mcr.microsoft.com/dotnet/sdk:7.0 AS build
WORKDIR /src

# Копируем файлы проекта
COPY ["ServiceOrderingSystem.Web/ServiceOrderingSystem.Web.csproj", "ServiceOrderingSystem.Web/"]
COPY ["ServiceOrderingSystem.Data/ServiceOrderingSystem.Data.csproj", "ServiceOrderingSystem.Data/"]
COPY ["ServiceOrderingSystem.Services/ServiceOrderingSystem.Services.csproj", "ServiceOrderingSystem.Services/"]
COPY ["ServiceOrderingSystem.Common/ServiceOrderingSystem.Common.csproj", "ServiceOrderingSystem.Common/"]

# Восстанавливаем зависимости
RUN dotnet restore "ServiceOrderingSystem.Web/ServiceOrderingSystem.Web.csproj"

# Копируем весь исходный код
COPY . .

# Собираем приложение
WORKDIR "/src/ServiceOrderingSystem.Web"
RUN dotnet build "ServiceOrderingSystem.Web.csproj" -c Release -o /app/build

# Publish stage
FROM build AS publish
RUN dotnet publish "ServiceOrderingSystem.Web.csproj" -c Release -o /app/publish

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:7.0 AS final
WORKDIR /app

# Устанавливаем часовой пояс (опционально)
RUN apt-get update && apt-get install -y tzdata && rm -rf /var/lib/apt/lists/*

COPY --from=publish /app/publish .

# Открываем порт
EXPOSE 80
EXPOSE 443

# Переменная окружения для ASPNETCORE_URLS
ENV ASPNETCORE_URLS=http://+:80

# Запускаем приложение
ENTRYPOINT ["dotnet", "ServiceOrderingSystem.Web.dll"]
```

### .dockerignore файл

Создайте файл `.dockerignore`:

```
**/.classpath
**/.dockerignore
**/.env
**/.git
**/.gitignore
**/.project
**/.settings
**/.toolstarget
**/.vs
**/.vscode
**/*.*proj.user
**/*.dbmdl
**/*.jfm
**/azds.yaml
**/bin
**/charts
**/docker-compose*
**/Dockerfile*
**/node_modules
**/npm-debug.log
**/obj
**/secrets.dev.yaml
**/values.dev.yaml
LICENSE
README.md
```

### docker-compose.yml для оркестрации

Создайте файл `docker-compose.yml` в корне проекта:

```yaml
version: '3.8'

services:
  # PostgreSQL база данных
  postgres:
    image: postgres:15-alpine
    container_name: serviceorder-postgres
    environment:
      POSTGRES_USER: admin
      POSTGRES_PASSWORD: Admin@12345
      POSTGRES_DB: ServiceOrderingDb
      TZ: UTC
    ports:
      - "5432:5432"
    volumes:
      - postgres_data:/var/lib/postgresql/data
      # Опционально: инициализация БД при старте
      - ./init-db.sql:/docker-entrypoint-initdb.d/init.sql
    healthcheck:
      test: ["CMD-SHELL", "pg_isready -U admin -d ServiceOrderingDb"]
      interval: 10s
      timeout: 5s
      retries: 5
    networks:
      - serviceorder-network
    restart: unless-stopped

  # ASP.NET Core приложение
  web:
    build:
      context: .
      dockerfile: Dockerfile
    container_name: serviceorder-web
    environment:
      - ASPNETCORE_ENVIRONMENT=Production
      - ASPNETCORE_URLS=http://+:80
      - ConnectionStrings__DefaultConnection=Host=postgres;Port=5432;Database=ServiceOrderingDb;Username=admin;Password=Admin@12345
    ports:
      - "8080:80"
      - "8443:443"
    depends_on:
      postgres:
        condition: service_healthy
    volumes:
      - ./logs:/app/logs
    networks:
      - serviceorder-network
    restart: unless-stopped

  # PgAdmin для управления БД (опционально)
  pgadmin:
    image: dpage/pgadmin4:latest
    container_name: serviceorder-pgadmin
    environment:
      PGADMIN_DEFAULT_EMAIL: admin@example.com
      PGADMIN_DEFAULT_PASSWORD: admin
    ports:
      - "5050:80"
    depends_on:
      - postgres
    networks:
      - serviceorder-network
    restart: unless-stopped

volumes:
  postgres_data:
    driver: local

networks:
  serviceorder-network:
    driver: bridge
```

### appsettings.Production.json для Production окружения

Создайте файл `appsettings.Production.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=postgres;Port=5432;Database=ServiceOrderingDb;Username=admin;Password=Admin@12345"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft": "Warning",
      "Microsoft.EntityFrameworkCore": "Warning"
    },
    "File": {
      "Path": "logs/app.log",
      "Rolling": "day"
    }
  },
  "AllowedHosts": "*",
  "Serilog": {
    "MinimumLevel": "Information",
    "WriteTo": [
      {
        "Name": "Console"
      },
      {
        "Name": "File",
        "Args": {
          "path": "logs/app-.txt",
          "rollingInterval": "Day",
          "outputTemplate": "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj}{NewLine}{Exception}"
        }
      }
    ]
  }
}
```

### init-db.sql - Инициализация БД (опционально)

Создайте файл `init-db.sql`:

```sql
-- Этот скрипт выполнится при первом запуске контейнера PostgreSQL
-- Здесь можно добавить начальные данные или роли

-- Создаем расширения
CREATE EXTENSION IF NOT EXISTS "uuid-ossp";

-- Создаем роли для приложения
CREATE ROLE app_user WITH LOGIN PASSWORD 'App@User123';
GRANT CONNECT ON DATABASE "ServiceOrderingDb" TO app_user;

-- Создаем схемы
CREATE SCHEMA IF NOT EXISTS public;

-- Даем права доступа
ALTER DEFAULT PRIVILEGES IN SCHEMA public GRANT SELECT, INSERT, UPDATE, DELETE ON TABLES TO app_user;
ALTER DEFAULT PRIVILEGES IN SCHEMA public GRANT USAGE, SELECT ON SEQUENCES TO app_user;
```

---

## 14. ИНСТРУКЦИИ ПО ЗАПУСКУ С DOCKER

### Способ 1: Использование docker-compose (РЕКОМЕНДУЕТСЯ)

#### Предварительные требования:
- Docker 20.10+
- Docker Compose 1.29+

#### Шаги:

**1. Клонируем репозиторий:**
```bash
git clone https://github.com/yourusername/ServiceOrderingSystem.git
cd ServiceOrderingSystem
```

**2. Строим и запускаем контейнеры:**
```bash
# Запуск в фоне
docker-compose up -d

# Запуск с логами (для разработки)
docker-compose up

# Пересборка образа (если изменился код)
docker-compose up -d --build
```

**3. Проверяем статус контейнеров:**
```bash
docker-compose ps
```

**4. Просмотр логов:**
```bash
# Логи приложения
docker-compose logs -f web

# Логи БД
docker-compose logs -f postgres

# Все логи
docker-compose logs -f
```

**5. Применение миграций (если требуется):**
```bash
# Вход в контейнер приложения
docker-compose exec web bash

# Применение миграций
dotnet ef database update

# Выход из контейнера
exit
```

**6. Доступ к приложению:**
- Web приложение: `http://localhost:8080`
- PgAdmin: `http://localhost:5050`
  - Email: admin@example.com
  - Password: admin

**7. Остановка контейнеров:**
```bash
# Остановка без удаления данных
docker-compose stop

# Остановка и удаление контейнеров
docker-compose down

# Остановка и удаление всего (включая данные!)
docker-compose down -v
```

---

### Способ 2: Ручная сборка Docker образа

**1. Сборка образа:**
```bash
docker build -t serviceorder-web:1.0 .
```

**2. Запуск контейнера PostgreSQL:**
```bash
docker run -d \
  --name serviceorder-postgres \
  -e POSTGRES_USER=admin \
  -e POSTGRES_PASSWORD=Admin@12345 \
  -e POSTGRES_DB=ServiceOrderingDb \
  -p 5432:5432 \
  -v postgres_data:/var/lib/postgresql/data \
  postgres:15-alpine
```

**3. Запуск приложения:**
```bash
docker run -d \
  --name serviceorder-web \
  -e ConnectionStrings__DefaultConnection="Host=serviceorder-postgres;Port=5432;Database=ServiceOrderingDb;Username=admin;Password=Admin@12345" \
  -p 8080:80 \
  --link serviceorder-postgres \
  serviceorder-web:1.0
```

---

### Способ 3: Развертывание на Linux сервер

#### Подготовка сервера (Ubuntu/Debian):

**1. Установка Docker:**
```bash
curl -fsSL https://get.docker.com -o get-docker.sh
sudo sh get-docker.sh

# Добавляем текущего пользователя в группу docker
sudo usermod -aG docker $USER
```

**2. Установка Docker Compose:**
```bash
sudo curl -L "https://github.com/docker/compose/releases/latest/download/docker-compose-$(uname -s)-$(uname -m)" -o /usr/local/bin/docker-compose
sudo chmod +x /usr/local/bin/docker-compose
```

**3. Клонируем проект:**
```bash
git clone https://github.com/yourusername/ServiceOrderingSystem.git
cd ServiceOrderingSystem
```

**4. Запускаем docker-compose:**
```bash
docker-compose up -d
```

**5. Проверяем статус:**
```bash
docker-compose ps
```

#### Настройка Nginx как reverse proxy (опционально):

Создайте `/etc/nginx/sites-available/serviceorder`:

```nginx
server {
    listen 80;
    server_name yourdomain.com www.yourdomain.com;

    # Редирект на HTTPS
    return 301 https://$server_name$request_uri;
}

server {
    listen 443 ssl http2;
    server_name yourdomain.com www.yourdomain.com;

    # SSL сертификаты (используйте Let's Encrypt)
    ssl_certificate /etc/letsencrypt/live/yourdomain.com/fullchain.pem;
    ssl_certificate_key /etc/letsencrypt/live/yourdomain.com/privkey.pem;

    # SSL конфигурация
    ssl_protocols TLSv1.2 TLSv1.3;
    ssl_ciphers HIGH:!aNULL:!MD5;
    ssl_prefer_server_ciphers on;

    location / {
        proxy_pass http://localhost:8080;
        proxy_http_version 1.1;
        proxy_set_header Upgrade $http_upgrade;
        proxy_set_header Connection keep-alive;
        proxy_set_header Host $host;
        proxy_set_header X-Real-IP $remote_addr;
        proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
        proxy_set_header X-Forwarded-Proto $scheme;
        proxy_cache_bypass $http_upgrade;
    }
}
```

Активируем сайт:
```bash
sudo ln -s /etc/nginx/sites-available/serviceorder /etc/nginx/sites-enabled/
sudo nginx -t
sudo systemctl restart nginx
```

---

## 15. DOCKER ЛУЧШИЕ ПРАКТИКИ

### 1. Оптимизация размера образа
```dockerfile
# Используйте alpine версии
FROM mcr.microsoft.com/dotnet/aspnet:7.0-alpine

# Удаляйте кеш пакетов
RUN apt-get update && apt-get install -y \
    curl \
    && rm -rf /var/lib/apt/lists/*
```

### 2. Использование секретов (для production)
```yaml
# docker-compose.yml с использованием .env файла
services:
  postgres:
    environment:
      POSTGRES_PASSWORD: ${POSTGRES_PASSWORD}
      POSTGRES_USER: ${POSTGRES_USER}
```

Создайте `.env` файл:
```env
POSTGRES_USER=admin
POSTGRES_PASSWORD=YourSecurePassword123!
ASPNETCORE_ENVIRONMENT=Production
```

### 3. Health checks в docker-compose
```yaml
healthcheck:
  test: ["CMD", "curl", "-f", "http://localhost:80/health"]
  interval: 30s
  timeout: 10s
  retries: 3
  start_period: 40s
```

### 4. Логирование
```yaml
services:
  web:
    logging:
      driver: "json-file"
      options:
        max-size: "10m"
        max-file: "3"
```

### 5. Resource limits
```yaml
services:
  web:
    deploy:
      resources:
        limits:
          cpus: '1'
          memory: 512M
        reservations:
          cpus: '0.5'
          memory: 256M
```

---

## 16. ПОЛЕЗНЫЕ DOCKER КОМАНДЫ

```bash
# Просмотр всех контейнеров
docker ps -a

# Просмотр образов
docker images

# Удаление контейнера
docker rm container_id

# Удаление образа
docker rmi image_id

# Проверка логов контейнера
docker logs -f container_id

# Вход в контейнер
docker exec -it container_id bash

# Очистка неиспользуемых ресурсов
docker system prune -a

# Инспекция контейнера (конфигурация, сеть, etc.)
docker inspect container_id

# Просмотр использования ресурсов
docker stats

# Построение образа с тегом
docker build -t name:tag .

# Публикация образа в реестр
docker push registry.com/name:tag
```

---

## 17. РАЗВЕРТЫВАНИЕ НА ПОПУЛЯРНЫЕ ОБЛАЧНЫЕ ПЛАТФОРМЫ

### Docker Hub
```bash
# Аутентификация
docker login

# Таг образа
docker tag serviceorder-web:1.0 yourusername/serviceorder-web:1.0

# Публикация
docker push yourusername/serviceorder-web:1.0
```

### AWS (Amazon Elastic Container Service)
```bash
# Логин в AWS ECR
aws ecr get-login-password --region us-east-1 | docker login --username AWS --password-stdin 123456789.dkr.ecr.us-east-1.amazonaws.com

# Таг образа
docker tag serviceorder-web:1.0 123456789.dkr.ecr.us-east-1.amazonaws.com/serviceorder-web:1.0

# Публикация в ECR
docker push 123456789.dkr.ecr.us-east-1.amazonaws.com/serviceorder-web:1.0
```

### Heroku
```bash
heroku login
heroku create serviceorder-app
heroku container:push web -a serviceorder-app
heroku container:release web -a serviceorder-app
```

### Google Cloud Run
```bash
# Аутентификация
gcloud auth login

# Таг образа
docker tag serviceorder-web:1.0 gcr.io/project-id/serviceorder-web:1.0

# Публикация
docker push gcr.io/project-id/serviceorder-web:1.0

# Развертывание
gcloud run deploy serviceorder-app --image gcr.io/project-id/serviceorder-web:1.0
```

---



- [ASP.NET Core Документация](https://docs.microsoft.com/aspnet/core)
- [Entity Framework Core](https://docs.microsoft.com/en-us/ef/core/)
- [PostgreSQL для .NET](https://www.npgsql.org/)
- [ASP.NET Identity](https://docs.microsoft.com/en-us/aspnet/core/security/authentication/identity)
- [Automapper](https://automapper.org/)
- [Fluent Validation](https://fluentvalidation.net/)

---

**Примечание**: Этот план является базовым шаблоном и может быть адаптирован согласно специфическим требованиям проекта.
