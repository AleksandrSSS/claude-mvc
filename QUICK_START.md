# 🚀 Быстрый Старт: Service Ordering System

Полнофункциональное приложение **ASP.NET Core MVC** готово к использованию! 

## 📦 Что вы получили

✅ **Полное рабочее приложение** с:
- 6 контроллеров (Home, Catalog, Cart, Orders, Dashboard, Account)
- 12 Razor Views
- 4 основных сервиса с бизнес-логикой
- 7 Entity классов для БД
- Unit тесты (OrderServiceTests)
- Docker контейнеризация
- SQL инициализация
- Bootstrap UI с CSS/JS

## ⚡ Вариант 1: Быстрый старт с Docker (РЕКОМЕНДУЕТСЯ)

```bash
# 1. Распакуйте архив
unzip ServiceOrderingSystem.zip
cd ServiceOrderingSystem

# 2. Запустите контейнеры
docker-compose up -d

# 3. Подождите 10-15 секунд, потом откройте браузер:
# 👉 http://localhost:8080
```

**Готово!** Приложение запущено с автоматической инициализацией БД.

## 💻 Вариант 2: Локальная разработка (.NET SDK)

### Требования
- [.NET 7.0 SDK](https://dotnet.microsoft.com/download)
- PostgreSQL 12+ (или используйте Docker для БД)

### Установка

```bash
# 1. Распакуйте архив
unzip ServiceOrderingSystem.zip
cd ServiceOrderingSystem

# 2. Восстановите NuGet пакеты
dotnet restore

# 3. Создайте базу данных
dotnet ef database update -p ServiceOrderingSystem.Data -s ServiceOrderingSystem.Web

# 4. Запустите приложение
dotnet run -p ServiceOrderingSystem.Web

# 5. Откройте браузер
# 👉 https://localhost:7165 (или указанный порт)
```

## 🔐 Учётные данные входа

### Администратор
```
Email:    admin@serviceorder.local
Пароль:  Admin@12345
```
→ Имеет доступ к админ-панели (/Dashboard)

### Тестовый клиент
Создайте через `/Account/Register`:
```
Любой Email
Пароль минимум 8 символов
```

## 🎯 Что попробовать

### 1️⃣ Как клиент:
- [ ] Перейти в `/Catalog` - просмотр услуг
- [ ] Выбрать услугу → Добавить в корзину (`/Cart`)
- [ ] Оформить заказ (`/Orders/Create`)
- [ ] Просмотреть заказ в `/Orders`

### 2️⃣ Как администратор:
- [ ] Войти как `admin@serviceorder.local`
- [ ] Перейти в `/Dashboard` - статистика
- [ ] Видеть все заказы в `/Dashboard/Orders`
- [ ] Управлять услугами в `/Dashboard/Services`

### 3️⃣ Базовые действия:
- Добавление услуги в каталог
- Изменение статуса заказа (Pending → InProgress → Completed)
- Просмотр истории заказов
- Расчёт стоимости с налогами

## 📂 Структура файлов

```
ServiceOrderingSystem/
├── ServiceOrderingSystem.Common/      ← Enum'ы, Константы, Исключения
├── ServiceOrderingSystem.Data/        ← Entity Framework, Миграции БД
├── ServiceOrderingSystem.Services/    ← Бизнес-логика, Сервисы
├── ServiceOrderingSystem.Web/         ← ASP.NET MVC (Контроллеры, Views)
│   ├── Controllers/                   ← 6 контроллеров
│   ├── Views/                         ← Razor страницы
│   ├── Models/                        ← ViewModels
│   └── Program.cs                     ← Точка входа, DI настройка
├── ServiceOrderingSystem.Tests/       ← Unit тесты
├── docker-compose.yml                 ← Полная конфигурация Docker
└── README.md                          ← Полная документация
```

## 🛠 Ключевые файлы

| Файл | Назначение |
|------|-----------|
| `Program.cs` | DI, Middleware, БД, Identity |
| `ApplicationDbContext.cs` | EF Core контекст + Seeding |
| `OrderService.cs` | Управление заказами |
| `CalculationService.cs` | Расчёт цены с налогами |
| `CartService.cs` | Корзина в сессии |
| `Controllers/*` | 6 MVC контроллеров |
| `Views/Shared/_Layout.cshtml` | Главный шаблон |

## 🔧 Полезные команды

### Локальная разработка

```bash
# Создать новую миграцию
dotnet ef migrations add AddNewColumn -p ServiceOrderingSystem.Data

# Применить миграции
dotnet ef database update -p ServiceOrderingSystem.Data

# Откатить миграцию
dotnet ef database update PreviousMigration -p ServiceOrderingSystem.Data

# Запустить тесты
dotnet test ServiceOrderingSystem.Tests
```

### Docker

```bash
# Просмотр статуса
docker-compose ps

# Логи приложения
docker-compose logs -f web

# Логи БД
docker-compose logs -f postgres

# Перезапуск
docker-compose restart

# Остановка
docker-compose down

# Полный сброс (опасно!)
docker-compose down -v
```

## 🚨 Если возникают проблемы

### "Connection refused"
```bash
# Убедитесь что PostgreSQL запущена
docker-compose ps

# Пересоздайте контейнеры
docker-compose down -v
docker-compose up -d
```

### "Port already in use"
Измените портовую маппировку в `docker-compose.yml`:
```yaml
ports:
  - "8081:80"  # Вместо 8080:80
```

### "No database provider"
```bash
dotnet add ServiceOrderingSystem.Data package Npgsql.EntityFrameworkCore.PostgreSQL
```

### Миграции не применяются
```bash
dotnet ef database drop -f
dotnet ef database update
```

## 📚 Функциональность

### ✅ Реализовано
- [x] Каталог услуг с категориями и поиском
- [x] Корзина покупок через сессию
- [x] Оформление заказов
- [x] История заказов для клиентов
- [x] Админ-панель с дашбордом
- [x] Управление услугами (CRUD)
- [x] Управление заказами (изменение статусов)
- [x] Профиль клиента
- [x] Расчёт стоимости с налогами (20%)
- [x] Аутентификация (Identity)
- [x] Unit тесты
- [x] Docker контейнеризация
- [x] Сеянные данные (6 демо услуг)

### 🚀 Возможные расширения
- [ ] Система рейтингов и отзывов
- [ ] Интеграция платежей (Stripe, YooKassa)
- [ ] Отправка email уведомлений
- [ ] SMS оповещения статуса
- [ ] Мобильное приложение
- [ ] Real-time уведомления (SignalR)
- [ ] Отчёты в Excel/PDF
- [ ] Интеграция API
- [ ] Многоязычность
- [ ] Расширенные аналитики

## 📖 Дополнительные ресурсы

- [ASP.NET Core Документация](https://docs.microsoft.com/aspnet/core)
- [Entity Framework Core](https://docs.microsoft.com/en-us/ef/core/)
- [Bootstrap Documentation](https://getbootstrap.com/docs/)
- [PostgreSQL Docs](https://www.postgresql.org/docs/)
- [Docker Hub](https://hub.docker.com/)

## 🎓 Что вы изучите

Открывая этот код, вы найдёте примеры:

✅ **Архитектура:**
- Clean Architecture (разделение слоёв)
- Service Layer паттерн
- Repository паттерн (к-во)
- Dependency Injection

✅ **ASP.NET Core:**
- MVC контроллеры
- Razor Pages (Views)
- Identity & Authentication
- Middleware

✅ **БД:**
- Entity Framework Core
- Миграции
- DbContext
- Связи между таблицами

✅ **Тестирование:**
- xUnit тесты
- Moq мокирование
- Unit тесты для сервисов

✅ **DevOps:**
- Dockerfile (многоступенчатая сборка)
- docker-compose оркестрация
- Nginx reverse proxy
- SSL/TLS конфигурация

## ❓ FAQ

**Q: Как добавить новую услугу?**  
A: Админ → Dashboard → Services → CreateService

**Q: Как изменить статус заказа?**  
A: Админ → Dashboard → Orders → Выбрать заказ → Change Status

**Q: Как работает корзина?**  
A: Данные хранятся в Session (in-memory). Очищается при закрытии браузера или явно.

**Q: Как развернуть на сервер?**  
A: Используйте предоставленные Docker файлы и Nginx конфиг.

**Q: Как расширить приложение?**  
A: Добавьте новые сервисы в Services, новые контроллеры, Views. Следуйте существующей архитектуре.

## 📞 Поддержка

Если возникнут вопросы - изучите:
1. `README.md` - полная документация
2. `Program.cs` - точка входа приложения
3. Комментарии в коде
4. Существующие Unit тесты

---

**🎉 Приложение готово к разработке и развертыванию!**

Удачи в разработке! 🚀
