# Развертывание ServiceOrderingSystem с Docker

Этот документ содержит пошаговые инструкции по развертыванию ASP.NET Core MVC приложения с PostgreSQL в Docker контейнерах.

## Содержание

1. [Предварительные требования](#предварительные-требования)
2. [Быстрый старт](#быстрый-старт)
3. [Структура Docker](#структура-docker)
4. [Управление контейнерами](#управление-контейнерами)
5. [Развертывание на сервер](#развертывание-на-сервер)
6. [Troubleshooting](#troubleshooting)

---

## Предварительные требования

### Минимальные требования:
- **Docker** 20.10 или выше
- **Docker Compose** 1.29 или выше
- **Git** для клонирования репозитория
- Минимум **2 GB оперативной памяти** на машине

### Проверка версий:
```bash
docker --version
docker-compose --version
```

---

## Быстрый старт

### 1. Клонируем репозиторий
```bash
git clone https://github.com/yourusername/ServiceOrderingSystem.git
cd ServiceOrderingSystem
```

### 2. Создаем .env файл
```bash
cp .env.example .env
```

Отредактируйте `.env` если нужно изменить пароли и параметры.

### 3. Запускаем приложение
```bash
# Запуск в фоновом режиме
docker-compose up -d

# Или с логами в консоли (для разработки)
docker-compose up
```

### 4. Проверяем статус
```bash
docker-compose ps
```

Вы должны увидеть три запущенных контейнера:
- `serviceorder-postgres` (PostgreSQL)
- `serviceorder-web` (ASP.NET Core приложение)
- `serviceorder-pgadmin` (UI для управления БД)

### 5. Открываем приложение в браузере
- **Web приложение**: http://localhost:8080
- **PgAdmin**: http://localhost:5050
  - Email: `admin@example.com`
  - Password: `admin`

---

## Структура Docker

### Dockerfile
Многоступенчатая сборка для оптимизации размера образа:
1. **Build stage** - сборка .NET приложения с SDK
2. **Publish stage** - публикация приложения в Release режиме
3. **Runtime stage** - финальный образ только с runtime для запуска

Преимущества:
- Меньший размер финального образа (350-400 MB вместо 2+ GB)
- Более безопасен (нет SDK в production)
- Быстрее запускается

### docker-compose.yml
Определяет три сервиса:

#### 1. **postgres** - PostgreSQL 15
```yaml
- Порт: 5432
- Данные сохраняются в volume `postgres_data`
- Health check для проверки доступности
- Автоматический перезапуск при падении
```

#### 2. **web** - ASP.NET Core приложение
```yaml
- Собирается из Dockerfile
- Порт: 8080 (для http)
- Зависит от postgres сервиса
- Использует переменные из .env
```

#### 3. **pgadmin** - Веб-интерфейс для PostgreSQL
```yaml
- Порт: 5050
- Для управления БД через браузер
- Опционально, можно удалить если не нужен
```

---

## Управление контейнерами

### Основные команды

#### Запуск контейнеров
```bash
# Запуск всех контейнеров в фоне
docker-compose up -d

# Запуск с пересборкой образа
docker-compose up -d --build

# Запуск с логами в консоли
docker-compose up
```

#### Остановка контейнеров
```bash
# Остановка контейнеров (данные сохраняются)
docker-compose stop

# Полная остановка и удаление контейнеров (данные сохраняются в volumes)
docker-compose down

# Полное удаление всего включая volumes (ОСТОРОЖНО!)
docker-compose down -v
```

#### Просмотр логов
```bash
# Логи конкретного сервиса
docker-compose logs -f web
docker-compose logs -f postgres
docker-compose logs -f pgadmin

# Все логи с временем
docker-compose logs -f --timestamps

# Логи за последние 100 строк
docker-compose logs web --tail=100
```

#### Вход в контейнер
```bash
# В контейнер приложения (bash)
docker-compose exec web bash

# В контейнер PostgreSQL (psql)
docker-compose exec postgres psql -U admin -d ServiceOrderingDb

# Выход из контейнера
exit
```

#### Перезапуск контейнеров
```bash
# Перезапуск всех
docker-compose restart

# Перезапуск одного сервиса
docker-compose restart web
docker-compose restart postgres
```

### Работа с БД

#### Применение миграций EF Core
```bash
# Входим в контейнер приложения
docker-compose exec web bash

# Применяем миграции
dotnet ef database update

# Выход
exit
```

#### Создание новой миграции
```bash
# Входим в контейнер
docker-compose exec web bash

# Создаем миграцию
dotnet ef migrations add MigrationName

# Применяем ее
dotnet ef database update

# Выход
exit
```

#### Подключение к БД через DBeaver/pgAdmin
```
Host: localhost
Port: 5432
Database: ServiceOrderingDb
Username: admin
Password: Admin@12345
```

### Просмотр использования ресурсов
```bash
# Статистика использования ресурсов контейнерами
docker stats

# Инспекция контейнера
docker inspect serviceorder-web
```

---

## Развертывание на сервер

### Подготовка Linux сервера (Ubuntu/Debian)

#### 1. SSH подключение к серверу
```bash
ssh user@your-server-ip
```

#### 2. Установка Docker
```bash
curl -fsSL https://get.docker.com -o get-docker.sh
sudo sh get-docker.sh

# Добавляем пользователя в группу docker (чтобы не писать sudo)
sudo usermod -aG docker $USER

# Применяем новые права доступа
newgrp docker
```

#### 3. Установка Docker Compose
```bash
# Загружаем последнюю версию
DOCKER_COMPOSE_VERSION=$(curl -s https://api.github.com/repos/docker/compose/releases/latest | grep 'tag_name' | cut -d'"' -f4)

sudo curl -L "https://github.com/docker/compose/releases/download/${DOCKER_COMPOSE_VERSION}/docker-compose-$(uname -s)-$(uname -m)" -o /usr/local/bin/docker-compose

# Даем права на выполнение
sudo chmod +x /usr/local/bin/docker-compose

# Проверяем установку
docker-compose --version
```

#### 4. Клонирование проекта
```bash
cd /opt
sudo git clone https://github.com/yourusername/ServiceOrderingSystem.git
cd ServiceOrderingSystem

# Даем права доступа пользователю
sudo chown -R $USER:$USER .
```

#### 5. Настройка переменных окружения
```bash
# Копируем пример файла
cp .env.example .env

# Редактируем для production
nano .env

# Рекомендуемые изменения для production:
# POSTGRES_PASSWORD=YourStrongPassword123!@
# PGADMIN_DEFAULT_PASSWORD=YourAdminPassword456!@
```

#### 6. Запуск приложения
```bash
docker-compose up -d

# Проверяем статус
docker-compose ps

# Смотрим логи
docker-compose logs -f web
```

#### 7. Применение миграций (если первый запуск)
```bash
docker-compose exec web dotnet ef database update
```

### Nginx как Reverse Proxy

#### Установка Nginx
```bash
sudo apt-get update
sudo apt-get install -y nginx
```

#### Создание конфигурации
```bash
sudo nano /etc/nginx/sites-available/serviceorder
```

Вставляем конфигурацию:
```nginx
upstream app {
    server 127.0.0.1:8080;
}

# Редирект с HTTP на HTTPS
server {
    listen 80;
    server_name yourdomain.com www.yourdomain.com;
    return 301 https://$server_name$request_uri;
}

# HTTPS конфигурация
server {
    listen 443 ssl http2;
    server_name yourdomain.com www.yourdomain.com;

    # SSL сертификаты (из Let's Encrypt)
    ssl_certificate /etc/letsencrypt/live/yourdomain.com/fullchain.pem;
    ssl_certificate_key /etc/letsencrypt/live/yourdomain.com/privkey.pem;

    # SSL параметры
    ssl_protocols TLSv1.2 TLSv1.3;
    ssl_ciphers HIGH:!aNULL:!MD5;
    ssl_prefer_server_ciphers on;
    ssl_session_cache shared:SSL:10m;
    ssl_session_timeout 10m;

    # Логи
    access_log /var/log/nginx/serviceorder_access.log;
    error_log /var/log/nginx/serviceorder_error.log;

    # Проксирование на приложение
    location / {
        proxy_pass http://app;
        proxy_http_version 1.1;
        
        # Заголовки
        proxy_set_header Upgrade $http_upgrade;
        proxy_set_header Connection keep-alive;
        proxy_set_header Host $host;
        proxy_set_header X-Real-IP $remote_addr;
        proxy_set_header X-Forwarded-For $proxy_add_x_forwarded_for;
        proxy_set_header X-Forwarded-Proto $scheme;
        proxy_set_header X-Forwarded-Host $server_name;
        
        # Таймауты
        proxy_connect_timeout 60s;
        proxy_send_timeout 60s;
        proxy_read_timeout 60s;
        
        proxy_cache_bypass $http_upgrade;
    }

    # Статические файлы (опционально)
    location ~* ^/wwwroot/ {
        expires 1y;
        add_header Cache-Control "public, immutable";
    }
}
```

#### Активация сайта
```bash
# Создаем симлинк на enabled сайты
sudo ln -s /etc/nginx/sites-available/serviceorder /etc/nginx/sites-enabled/

# Удаляем default сайт если нужно
sudo rm /etc/nginx/sites-enabled/default

# Проверяем конфигурацию
sudo nginx -t

# Перезагружаем Nginx
sudo systemctl restart nginx
```

#### Установка SSL сертификата (Let's Encrypt)
```bash
# Установка Certbot
sudo apt-get install -y certbot python3-certbot-nginx

# Получение сертификата
sudo certbot certonly --nginx -d yourdomain.com -d www.yourdomain.com

# Автоматическое обновление
sudo systemctl enable certbot.timer
sudo systemctl start certbot.timer
```

### Настройка системного сервиса для Docker Compose (опционально)

Создайте файл `/etc/systemd/system/docker-compose-app.service`:

```ini
[Unit]
Description=Docker Compose Application
Requires=docker.service
After=docker.service

[Service]
Type=simple
WorkingDirectory=/opt/ServiceOrderingSystem
ExecStart=/usr/local/bin/docker-compose up
ExecStop=/usr/local/bin/docker-compose down
Restart=on-failure
RestartSec=10s

[Install]
WantedBy=multi-user.target
```

Активация:
```bash
sudo systemctl daemon-reload
sudo systemctl enable docker-compose-app
sudo systemctl start docker-compose-app
```

### Мониторинг и резервные копии

#### Автоматическое резервное копирование БД
```bash
# Создаем скрипт
cat > /opt/backup_db.sh << 'EOF'
#!/bin/bash
BACKUP_DIR="/opt/backups"
mkdir -p $BACKUP_DIR
TIMESTAMP=$(date +%Y%m%d_%H%M%S)
docker-compose -f /opt/ServiceOrderingSystem/docker-compose.yml exec -T postgres \
  pg_dump -U admin ServiceOrderingDb | gzip > $BACKUP_DIR/backup_$TIMESTAMP.sql.gz
find $BACKUP_DIR -type f -mtime +7 -delete  # Удаляем старые резервные копии (старше 7 дней)
EOF

chmod +x /opt/backup_db.sh

# Добавляем в cron для ежедневного запуска в 3:00 AM
crontab -e
# Добавляем строку:
# 0 3 * * * /opt/backup_db.sh
```

---

## Troubleshooting

### Контейнер приложения не запускается

#### Проверяем логи:
```bash
docker-compose logs web
```

#### Частые ошибки:

**1. Connection timeout для БД**
```
System.TimeoutException: A timeout occurred...
```
Решение: Убедитесь что PostgreSQL контейнер запущен и healthy:
```bash
docker-compose ps
docker-compose logs postgres
```

**2. Port уже занят**
```
Error response from daemon: Ports are not available: exposing port TCP 8080 -> 0.0.0.0:0: listen tcp 0.0.0.0:8080: bind: address already in use
```
Решение: Измените портовую映射 в docker-compose.yml:
```yaml
ports:
  - "8081:80"  # Используйте другой порт
```

**3. Out of Memory**
```
OOMKilled
```
Решение: Увеличьте лимит памяти или закройте другие приложения.

### PostgreSQL контейнер не запускается

#### Проверяем логи:
```bash
docker-compose logs postgres
```

#### Очистка поврежденных данных:
```bash
# Удаляем volume (ОСТОРОЖНО - потеряются данные!)
docker-compose down -v

# Пересоздаем контейнеры с чистой БД
docker-compose up -d
```

### Не могу подключиться к приложению через 8080

```bash
# Проверяем открыт ли порт
sudo netstat -tlnp | grep 8080

# Если firewall блокирует порт (на сервере)
sudo ufw allow 8080
sudo ufw allow 80
sudo ufw allow 443
```

### Медленная работа приложения

#### Оптимизация:

1. **Увеличьте ресурсы контейнера** в docker-compose.yml:
```yaml
services:
  web:
    deploy:
      resources:
        limits:
          cpus: '2'
          memory: 1G
        reservations:
          cpus: '1'
          memory: 512M
```

2. **Оптимизируйте запросы к БД**:
```bash
# Включите логирование медленных запросов
docker-compose exec postgres psql -U admin ServiceOrderingDb -c "
ALTER SYSTEM SET log_min_duration_statement = 1000;
SELECT pg_reload_conf();
"
```

### Потеря данных при удалении контейнеров

**ВАЖНО**: Убедитесь что используете volumes для сохранения данных!

Правильно:
```bash
docker-compose down  # Останавливает контейнеры, но сохраняет volumes
```

Опасно:
```bash
docker-compose down -v  # Удаляет volumes и все данные!
```

---

## Полезные команды

```bash
# Просмотр всех контейнеров
docker-compose ps -a

# Просмотр образов
docker images

# Просмотр volumes
docker volume ls

# Просмотр сетей
docker network ls

# Очистка неиспользуемых ресурсов
docker system prune -a

# Полная пересборка всего
docker-compose down -v && docker-compose up -d --build

# Экспорт БД
docker-compose exec -T postgres pg_dump -U admin ServiceOrderingDb > backup.sql

# Импорт БД
docker-compose exec -T postgres psql -U admin ServiceOrderingDb < backup.sql
```

---

## Дополнительные ресурсы

- [Docker Documentation](https://docs.docker.com/)
- [Docker Compose Documentation](https://docs.docker.com/compose/)
- [PostgreSQL Docker Hub](https://hub.docker.com/_/postgres)
- [ASP.NET Core Docker Images](https://hub.docker.com/_/microsoft-dotnet-aspnet)

---

**Автор**: Your Name  
**Последнее обновление**: 2024  
**Версия Docker**: 20.10+  
**Версия Docker Compose**: 1.29+
