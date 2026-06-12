# 📦 Service Ordering System

Полнофункциональная веб-система управления заказами услуг, построенная на ASP.NET Core MVC и PostgreSQL.

## 🎯 Возможности

- ✅ **Каталог услуг** с категориями и поиском
- ✅ **Корзина покупок** со счетом сессии
- ✅ **Система заказов** с отслеживанием статуса
- ✅ **Профиль клиента** с историей заказов
- ✅ **Админ-панель** для управления услугами и заказами
- ✅ **Аутентификация** через ASP.NET Identity
- ✅ **Расчет стоимости** с налогами и скидками
- ✅ **Опции услуг** с дополнительными платежами
- ✅ **Docker-контейнеризация** для легкого развертывания
- ✅ **Unit тесты** для критических компонентов

## 🛠 Технологический стек

- **Backend**: ASP.NET Core 7.0 MVC
- **БД**: PostgreSQL 15
- **ORM**: Entity Framework Core 7.0
- **Аутентификация**: ASP.NET Identity
- **Маппинг**: AutoMapper
- **Логирование**: Serilog
- **Frontend**: Bootstrap 5, Razor Pages
- **Контейнеризация**: Docker & Docker Compose
- **Тестирование**: xUnit, Moq

## 📋 Структура проекта

```
ServiceOrderingSystem/
├── ServiceOrderingSystem.Common/      # Общие классы, enum'ы, исключения
├── ServiceOrderingSystem.Data/        # Entity Framework, миграции, контекст БД
├── ServiceOrderingSystem.Services/    # Бизнес-логика, сервисы, DTOs
├── ServiceOrderingSystem.Web/         # ASP.NET Core MVC, контроллеры, views
├── ServiceOrderingSystem.Tests/       # Unit тесты
├── Dockerfile                         # Конфигурация контейнера
├── docker-compose.yml                 # Оркестрация сервисов
└── README.md                          # Документация
```

## 🚀 Быстрый старт

### Требования
- .NET 7.0 SDK
- PostgreSQL 12+ ИЛИ Docker & Docker Compose
- Git

### Локальная разработка

```bash
# 1. Клонируем репозиторий
git clone https://github.com/yourusername/ServiceOrderingSystem.git
cd ServiceOrderingSystem

# 2. Устанавливаем зависимости
dotnet restore

# 3. Создаем и применяем миграции БД
dotnet ef database update -p ServiceOrderingSystem.Data -s ServiceOrderingSystem.Web

# 4. Запускаем приложение
dotnet run -p ServiceOrderingSystem.Web

# Приложение доступно на http://localhost:5000
```

### Docker развертывание (рекомендуется)

```bash
# 1. Клонируем репозиторий
git clone https://github.com/yourusername/ServiceOrderingSystem.git
cd ServiceOrderingSystem

# 2. Запускаем контейнеры
docker-compose up -d

# 3. Проверяем статус
docker-compose ps

# Приложение доступно на http://localhost:8080
```

## 👤 Учётные данные (по умолчанию)

**Администратор:**
- Email: `admin@serviceorder.local`
- Пароль: `Admin@12345`

**Для клиентов:** Выполнить регистрацию при первом входе

## 📊 Использование

### Для клиентов

1. **Регистрация/Вход** → Перейдите на `/Account/Register` или `/Account/Login`
2. **Просмотр каталога** → `/Catalog` - полный список услуг
3. **Добавление в корзину** → Выберите услугу и добавьте в `/Cart`
4. **Оформление заказа** → `/Orders/Create` - заполните данные доставки
5. **История заказов** → `/Orders` - отслеживание статуса

### Для администраторов

1. **Панель управления** → `/Dashboard` - общая статистика
2. **Управление услугами** → `/Dashboard/Services` - создание/редактирование
3. **Управление заказами** → `/Dashboard/Orders` - изменение статусов
4. **Назначение исполнителей** → Выберите заказ и назначьте ответственного

## 🧪 Тестирование

```bash
# Запуск всех unit тестов
dotnet test ServiceOrderingSystem.Tests

# Запуск тестов с подробным выводом
dotnet test ServiceOrderingSystem.Tests -v detailed

# Запуск конкретного теста
dotnet test ServiceOrderingSystem.Tests -k OrderServiceTests
```

## 📚 API/Контроллеры

### HomeController (`/Home`)
- `GET /` - Главная страница
- `GET /About` - О приложении
- `GET /Contact` - Контакты

### CatalogController (`/Catalog`)
- `GET /Catalog` - Список услуг
- `GET /Catalog/Details/{id}` - Детали услуги
- `GET /Catalog?categoryId={id}` - Фильтр по категории
- `GET /Catalog?search={term}` - Поиск

### CartController (`/Cart`)
- `GET /Cart` - Просмотр корзины
- `POST /Cart/Add` - Добавить товар
- `POST /Cart/UpdateQuantity` - Обновить количество
- `POST /Cart/Remove` - Удалить товар
- `POST /Cart/Clear` - Очистить корзину

### OrdersController (`/Orders`)
- `GET /Orders` - История заказов
- `GET /Orders/Details/{id}` - Детали заказа
- `GET /Orders/Create` - Форма создания
- `POST /Orders/Create` - Создать заказ
- `POST /Orders/Cancel/{id}` - Отменить заказ

### DashboardController (`/Dashboard`)
- `GET /Dashboard` - Статистика (только Admin)
- `GET /Dashboard/Orders` - Список заказов
- `GET /Dashboard/Services` - Управление услугами
- `POST /Dashboard/CreateService` - Создать услугу
- `POST /Dashboard/UpdateOrderStatus` - Изменить статус

### AccountController (`/Account`)
- `GET /Account/Login` - Страница входа
- `POST /Account/Login` - Вход
- `GET /Account/Register` - Регистрация
- `POST /Account/Register` - Создать аккаунт
- `POST /Account/Logout` - Выход
- `GET /Account/Profile` - Профиль
- `POST /Account/UpdateProfile` - Обновить профиль

## 🔐 Безопасность

- ✅ HTTPS everywhere
- ✅ SQL injection защита (EF Core)
- ✅ CSRF токены в формах
- ✅ Хеширование паролей (Identity)
- ✅ Role-based авторизация
- ✅ Логирование подозрительной активности
- ✅ Защита от XSS атак (Razor encoding)

## 📝 База данных

### Таблицы

| Таблица | Описание |
|---------|---------|
| `ServiceCategories` | Категории услуг |
| `Services` | Услуги |
| `ServiceOptions` | Опции услуг |
| `Customers` | Клиенты |
| `Orders` | Заказы |
| `OrderItems` | Товары в заказах |
| `AspNetUsers` | Пользователи (Identity) |
| `AspNetRoles` | Роли пользователей |

### Миграции

```bash
# Создание новой миграции
dotnet ef migrations add MigrationName -p ServiceOrderingSystem.Data -s ServiceOrderingSystem.Web

# Применение миграции
dotnet ef database update -p ServiceOrderingSystem.Data -s ServiceOrderingSystem.Web

# Откат последней миграции
dotnet ef database update -1 -p ServiceOrderingSystem.Data -s ServiceOrderingSystem.Web
```

## 🐛 Troubleshooting

### "Connection refused" при подключении к БД

```bash
# Проверьте что PostgreSQL запущена
docker-compose ps

# Пересоздайте контейнеры
docker-compose down -v
docker-compose up -d
```

### Миграции не применяются

```bash
# Полный откат и пересоздание БД
dotnet ef database drop -f -p ServiceOrderingSystem.Data
dotnet ef database update -p ServiceOrderingSystem.Data -s ServiceOrderingSystem.Web
```

### Ошибка "No database provider"

Убедитесь что EF Core для PostgreSQL установлен:
```bash
dotnet add ServiceOrderingSystem.Data package Npgsql.EntityFrameworkCore.PostgreSQL
```

## 📖 Дополнительная документация

- [ASP.NET Core MVC Документация](https://docs.microsoft.com/aspnet/core)
- [Entity Framework Core](https://docs.microsoft.com/en-us/ef/core/)
- [PostgreSQL Documentation](https://www.postgresql.org/docs/)
- [Docker Documentation](https://docs.docker.com/)

## 🤝 Внесение вклада

1. Форкните репозиторий
2. Создайте feature ветку (`git checkout -b feature/AmazingFeature`)
3. Commit изменения (`git commit -m 'Add some AmazingFeature'`)
4. Push на ветку (`git push origin feature/AmazingFeature`)
5. Откройте Pull Request

## 📄 Лицензия

Этот проект лицензирован под MIT License - смотрите файл LICENSE.

## 👨‍💻 Автор

Создано как демонстрационное приложение для обучения ASP.NET Core.

## 📞 Контакты

- 📧 Email: support@serviceorder.local
- 🐛 Issues: [GitHub Issues](https://github.com/yourusername/ServiceOrderingSystem/issues)
- 💬 Discussions: [GitHub Discussions](https://github.com/yourusername/ServiceOrderingSystem/discussions)

---

**Последнее обновление**: 2024  
**Версия**: 1.0.0  
**Статус**: ✅ Production-ready
