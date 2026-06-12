# Docker & Docker Compose Шпаргалка

## БЫСТРЫЕ КОМАНДЫ

### Запуск приложения
```bash
# Запуск в фоне
docker-compose up -d

# Запуск с логами
docker-compose up

# Пересборка образов перед запуском
docker-compose up -d --build

# Запуск конкретного сервиса
docker-compose up -d web
```

### Остановка приложения
```bash
# Остановка контейнеров (данные сохраняются)
docker-compose stop

# Остановка и удаление контейнеров (данные в volumes сохраняются)
docker-compose down

# Остановка, удаление контейнеров и volumes (ОСТОРОЖНО!)
docker-compose down -v

# Остановка конкретного сервиса
docker-compose stop web
```

### Просмотр статуса
```bash
# Список запущенных контейнеров
docker-compose ps

# Список всех контейнеров (включая остановленные)
docker-compose ps -a

# Просмотр логов
docker-compose logs -f

# Логи конкретного сервиса
docker-compose logs -f web
docker-compose logs -f postgres
docker-compose logs -f pgadmin

# Последние 100 строк логов
docker-compose logs web --tail=100

# Логи с временем
docker-compose logs -f --timestamps
```

### Вход в контейнеры
```bash
# Bash в контейнер приложения
docker-compose exec web bash

# PostgreSQL CLI в контейнер БД
docker-compose exec postgres psql -U admin -d ServiceOrderingDb

# Выход из контейнера
exit
```

---

## УПРАВЛЕНИЕ КОНТЕЙНЕРАМИ

### Базовые команды
```bash
# Перезапуск контейнеров
docker-compose restart

# Перезапуск конкретного сервиса
docker-compose restart web

# Пауза/возобновление контейнеров
docker-compose pause
docker-compose unpause

# Удаление остановленных контейнеров
docker-compose rm

# Просмотр всех images
docker images

# Удаление неиспользуемых images
docker image prune
docker image prune -a  # Удалить все неиспользуемые
```

### Просмотр ресурсов
```bash
# Статистика использования ресурсов
docker stats

# Инспекция контейнера (вся информация)
docker inspect serviceorder-web

# Информация о конкретном контейнере
docker-compose exec web uname -a

# Проверка места на диске в контейнере
docker-compose exec web df -h
```

---

## РАБОТА С БД (PostgreSQL)

### SQL команды в контейнере PostgreSQL
```bash
# Входим в контейнер
docker-compose exec postgres bash

# Подключаемся к БД
psql -U admin -d ServiceOrderingDb

# Внутри psql:
\dt                              # Список таблиц
\d table_name                    # Структура таблицы
SELECT * FROM pg_stat_statements # Статистика запросов
\q                               # Выход из psql
```

### EF Core миграции
```bash
# Входим в контейнер приложения
docker-compose exec web bash

# Просмотр примененных миграций
dotnet ef migrations list

# Создание новой миграции
dotnet ef migrations add MigrationName

# Применение миграций
dotnet ef database update

# Откат на предыдущую миграцию
dotnet ef database update PreviousMigrationName

# Создание скрипта SQL миграции
dotnet ef migrations script -o migration.sql

# Выход из контейнера
exit
```

### Резервные копии БД
```bash
# Экспорт БД в SQL файл
docker-compose exec -T postgres pg_dump -U admin ServiceOrderingDb > backup.sql

# Экспорт сжатый (gzip)
docker-compose exec -T postgres pg_dump -U admin ServiceOrderingDb | gzip > backup.sql.gz

# Импорт БД из файла
docker-compose exec -T postgres psql -U admin ServiceOrderingDb < backup.sql

# Импорт сжатого файла
gunzip -c backup.sql.gz | docker-compose exec -T postgres psql -U admin ServiceOrderingDb
```

---

## РАБОТА С ОБРАЗАМИ

### Сборка образов
```bash
# Сборка образа из Dockerfile
docker build -t serviceorder-web:1.0 .

# Сборка с output
docker build -t serviceorder-web:1.0 . --progress=plain

# Сборка с кешем (быстрее)
docker build -t serviceorder-web:1.0 . --cache-from serviceorder-web:latest

# Пересборка образа без кеша
docker build --no-cache -t serviceorder-web:1.0 .
```

### Управление образами
```bash
# Список всех образов
docker images

# Удаление образа
docker rmi serviceorder-web:1.0

# Просмотр истории слоев
docker history serviceorder-web:1.0

# Инспекция образа
docker inspect serviceorder-web:1.0

# Таг образа
docker tag serviceorder-web:1.0 username/serviceorder-web:1.0

# Публикация на Docker Hub
docker push username/serviceorder-web:1.0
```

---

## РАЗВЕРТЫВАНИЕ И ПУБЛИКАЦИЯ

### Docker Hub
```bash
# Логин на Docker Hub
docker login

# Таг образа с юзернеймом
docker tag serviceorder-web:1.0 yourusername/serviceorder-web:1.0

# Публикация
docker push yourusername/serviceorder-web:1.0

# Пулл образа
docker pull yourusername/serviceorder-web:1.0
```

### AWS ECR (Elastic Container Registry)
```bash
# Логин в AWS ECR
aws ecr get-login-password --region us-east-1 | docker login --username AWS --password-stdin 123456789.dkr.ecr.us-east-1.amazonaws.com

# Таг образа для ECR
docker tag serviceorder-web:1.0 123456789.dkr.ecr.us-east-1.amazonaws.com/serviceorder-web:1.0

# Публикация в ECR
docker push 123456789.dkr.ecr.us-east-1.amazonaws.com/serviceorder-web:1.0
```

### Google Container Registry
```bash
# Логин в Google Cloud
gcloud auth configure-docker

# Таг образа для GCR
docker tag serviceorder-web:1.0 gcr.io/project-id/serviceorder-web:1.0

# Публикация в GCR
docker push gcr.io/project-id/serviceorder-web:1.0
```

---

## УГЛУБЛЕННАЯ ОТЛАДКА

### Просмотр деталей контейнера
```bash
# Полная информация о контейнере
docker-compose exec web docker inspect container_id

# Просмотр переменных окружения
docker-compose exec web env

# Просмотр использования памяти
docker-compose exec web free -h

# Просмотр загруженности CPU
docker-compose exec web top -b -n 1
```

### Сетевые команды
```bash
# Просмотр сетей
docker network ls

# Инспекция сети
docker network inspect serviceorder_serviceorder-network

# Тестирование подключения между контейнерами
docker-compose exec web ping postgres

# DNS разрешение между контейнерами
docker-compose exec web nslookup postgres
```

### Проверка портов
```bash
# Какие порты слушают контейнеры
docker-compose exec web netstat -tlnp

# Проверка открытых портов хоста
sudo netstat -tlnp | grep LISTEN

# Тест подключения к порту
docker-compose exec web curl -I http://localhost:80
```

---

## ОЧИСТКА И ОПТИМИЗАЦИЯ

### Удаление ненужных ресурсов
```bash
# Удаление остановленных контейнеров
docker container prune

# Удаление неиспользуемых images
docker image prune -a

# Удаление неиспользуемых volumes
docker volume prune

# Удаление неиспользуемых networks
docker network prune

# Полная очистка (ОСТОРОЖНО!)
docker system prune -a

# Очистка с деталями
docker system prune -a --volumes
```

### Просмотр использования места
```bash
# Использование места на диске Docker
docker system df

# Детальное использование
docker system df -v
```

---

## PRODUCTION КОМАНДЫ

### Логирование
```bash
# Настройка логирования контейнера
docker-compose logs -f --timestamps web

# Вывод последних 1000 строк
docker-compose logs web -n 1000

# Сохранение логов в файл
docker-compose logs web > logs.txt
```

### Мониторинг
```bash
# Мониторинг в реальном времени
watch -n 1 'docker-compose ps'

# Статистика ресурсов
docker stats --no-stream

# Просмотр событий Docker
docker events --filter type=container
```

### Обновление приложения
```bash
# Пересборка без downtime
docker-compose build web
docker-compose up -d --no-deps web

# Откат на предыдущую версию
docker-compose down
git checkout previous-tag
docker-compose build web
docker-compose up -d
```

### Backup и Restore
```bash
# Backup volume
docker run --rm -v serviceorder_postgres_data:/data -v $(pwd):/backup ubuntu tar czf /backup/postgres_backup.tar.gz -C /data .

# Restore volume
docker run --rm -v serviceorder_postgres_data:/data -v $(pwd):/backup ubuntu tar xzf /backup/postgres_backup.tar.gz -C /data

# Backup всего compose
tar czf serviceorder_backup.tar.gz docker-compose.yml .env logs/

# Restore
tar xzf serviceorder_backup.tar.gz
```

---

## ЧАСТЫЕ ОШИБКИ И РЕШЕНИЯ

### Port already in use
```bash
# Найти что занимает порт
sudo lsof -i :8080

# Убить процесс
sudo kill -9 PID

# Или в docker-compose.yml:
ports:
  - "8081:80"  # Использовать другой порт
```

### Permission denied
```bash
# Добавить пользователя в группу docker
sudo usermod -aG docker $USER

# Применить новые права
newgrp docker

# Или использовать sudo
sudo docker-compose up
```

### Out of Memory
```bash
# Проверить использование памяти
docker stats

# Удалить неиспользуемые контейнеры и образы
docker system prune -a

# Увеличить лимит памяти в docker-compose.yml
services:
  web:
    deploy:
      resources:
        limits:
          memory: 1G
```

### Database Connection Error
```bash
# Проверить что контейнер БД запущен
docker-compose ps

# Проверить логи БД
docker-compose logs postgres

# Проверить что приложение видит БД
docker-compose exec web ping postgres

# Перезапустить БД
docker-compose restart postgres
```

---

## ПОЛЕЗНЫЕ СКРИПТЫ

### Автоматический backup
```bash
#!/bin/bash
BACKUP_DIR="/opt/backups"
mkdir -p $BACKUP_DIR
TIMESTAMP=$(date +%Y%m%d_%H%M%S)
docker-compose -f /opt/ServiceOrderingSystem/docker-compose.yml exec -T postgres \
  pg_dump -U admin ServiceOrderingDb | gzip > $BACKUP_DIR/backup_$TIMESTAMP.sql.gz
find $BACKUP_DIR -type f -mtime +7 -delete
```

### Health check
```bash
#!/bin/bash
curl -f http://localhost:8080/health || docker-compose restart web
```

### Update и restart
```bash
#!/bin/bash
cd /opt/ServiceOrderingSystem
git pull
docker-compose build web
docker-compose up -d --no-deps web
docker-compose logs -f web
```

---

## ССЫЛКИ

- [Docker Docs](https://docs.docker.com/)
- [Docker Compose Docs](https://docs.docker.com/compose/)
- [Docker Hub](https://hub.docker.com/)
- [Play with Docker](https://www.play-with-docker.com/)

---

**Версия**: 1.0  
**Последнее обновление**: 2024
