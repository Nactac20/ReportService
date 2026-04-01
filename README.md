# Report Service

Сервис для работы с системой отчетов по конверсии просмотров/оплат товаров с агрегацией запросов для оптимизации затрат.

## Технологии

- .NET 10
- PostgreSQL + Entity Framework Core
- RabbitMQ
- gRPC + HTTP API
- Serilog (структурированное логирование)
- xUnit + Testcontainers (тестирование)
- Docker + Docker Compose

## Архитектура

Проект разделен на слои:

```
Domain         - Бизнес-сущности, доменные исключения, интерфейсы
Application    - CQRS команды/запросы, валидация, бизнес-логика
Infrastructure - Реализация доступа к данным, RabbitMQ, фоновые сервисы
Api            - gRPC и HTTP интерфейсы, middleware, логирование
Tests          - Unit и интеграционные тесты
```

### Ключевые особенности

- **Агрегация запросов** - несколько запросов за один период/товар обрабатываются одной пачкой, снижая затраты
- **Асинхронная обработка** - запросы поступают через RabbitMQ, обрабатываются в фоновом режиме
- **Надежность** - сохранение запросов в БД, retry-механизм, graceful shutdown
- **Наблюдаемость** - Correlation ID, структурированные логи, health checks
- **Тестирование** - интеграционные тесты с реальными контейнерами PostgreSQL и RabbitMQ

## Требования

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) (для запуска баз данных и тестов)
- [Git](https://git-scm.com/)

## Быстрый старт

### 1. Клонирование репозитория

```bash
git clone https://github.com/your-username/report-service.git
cd report-service
```

### 2. Настройка окружения

Скопируйте `.env.example` в `.env` и при необходимости измените параметры:

```bash
cp src/Api/.env.example src/Api/.env
```

### 3. Запуск инфраструктуры (PostgreSQL, RabbitMQ)

```bash
docker-compose up -d postgres rabbitmq
```

### 4. Применение миграций

```bash
cd src/Infrastructure
dotnet ef database update --startup-project ../Api
cd ../..
```

### 5. Запуск сервиса

```bash
cd src/Api
dotnet run
```

Сервис будет доступен по адресам:
- HTTP API: `http://localhost:5000`
- gRPC: `http://localhost:5000` (или `https://localhost:5001`)

## API

### HTTP API (для тестирования)

| Метод | Эндпоинт | Описание |
|-------|----------|----------|
| POST | `/api/test/create` | Создание отчета |
| GET | `/api/test/{requestId}` | Получение результата |
| GET | `/health` | Health check |

**Пример создания отчета:**

```bash
curl -X POST http://localhost:5000/api/test/create \
  -H "Content-Type: application/json" \
  -d '{
    "productId": 123,
    "orderId": 456,
    "periodFrom": "2024-01-01T00:00:00Z",
    "periodTo": "2024-01-31T23:59:59Z"
  }'
```

**Ответ:**
```json
{
  "requestId": "7bb398aa-804f-4ad7-896f-46cb4c67c542",
  "status": "Pending",
  "message": "Report request created successfully"
}
```

**Получение результата:**

```bash
curl http://localhost:5000/api/test/7bb398aa-804f-4ad7-896f-46cb4c67c542
```

### gRPC API

Протофайл: `src/Api/Grpc/Protos/report.proto`

```protobuf
service ReportService {
    rpc CreateReport (CreateReportRequest) returns (CreateReportResponse);
    rpc GetReportResult (GetReportResultRequest) returns (GetReportResultResponse);
}
```

Пример вызова с помощью `grpcurl`:

```bash
# Создание отчета
grpcurl -plaintext -d '{
  "product_id": 123,
  "order_id": 456,
  "period_from": "2024-01-01T00:00:00Z",
  "period_to": "2024-01-31T23:59:59Z"
}' localhost:5000 report.ReportService/CreateReport

# Получение результата
grpcurl -plaintext -d '{"request_id": "7bb398aa-804f-4ad7-896f-46cb4c67c542"}' \
  localhost:5000 report.ReportService/GetReportResult
```

## Тестирование

### Запуск всех тестов

```bash
dotnet test
```

### Запуск конкретного теста

```bash
dotnet test --filter "CreateReport_ShouldReturnOk"
```

### Структура тестов

| Проект | Тип | Описание |
|--------|-----|----------|
| `Domain.UnitTests` | Unit | Тесты доменных сущностей и исключений |
| `Application.UnitTests` | Unit | Тесты CQRS обработчиков |
| `Infrastructure.IntegrationTests` | Integration | Тесты репозитория с Testcontainers PostgreSQL |
| `Api.IntegrationTests` | Integration | Тесты API с Testcontainers PostgreSQL и RabbitMQ |

## Docker

### Запуск всего стека

```bash
docker-compose up -d
```

### Сервисы

| Сервис | Порт | Описание |
|--------|------|----------|
| `postgres` | 5432 | PostgreSQL база данных |
| `rabbitmq` | 5672, 15672 | RabbitMQ (15672 - Management UI) |
| `api` | 5000, 5001 | Report Service |

## Переменные окружения

| Переменная | Описание | Значение по умолчанию |
|------------|----------|---------------------|
| `POSTGRES_HOST` | Хост PostgreSQL | `localhost` |
| `POSTGRES_PORT` | Порт PostgreSQL | `5432` |
| `POSTGRES_DB` | Имя базы данных | `reportdb` |
| `POSTGRES_USER` | Пользователь PostgreSQL | `postgres` |
| `POSTGRES_PASSWORD` | Пароль PostgreSQL | `postgres` |
| `RABBITMQ_HOST` | Хост RabbitMQ | `localhost` |
| `RABBITMQ_PORT` | Порт RabbitMQ | `5672` |
| `RABBITMQ_USER` | Пользователь RabbitMQ | `guest` |
| `RABBITMQ_PASSWORD` | Пароль RabbitMQ | `guest` |
| `BATCH_SIZE` | Размер пачки для агрегации | `100` |
| `BATCH_INTERVAL_SECONDS` | Интервал обработки пачки (сек) | `5` |
| `MAX_RETRY_COUNT` | Максимальное количество повторов | `3` |

## Логирование

Сервис использует Serilog со структурированными логами:

- **Консоль** - цветной вывод с CorrelationId и ThreadId
- **Файл** - `logs/report-service-YYYYMMDD.log` с ротацией по дням

Пример лога:
```
[14:30:25 INF] abc123-456 17 Application.CreateReportCommandHandler Created report request 7bb398aa-804f-4ad7-896f-46cb4c67c542 for product 123
```

## Обработка ошибок

| Тип исключения | HTTP статус | Описание |
|----------------|-------------|----------|
| `InvalidPeriodException` | 400 | Невалидный период отчета |
| `InvalidReportStatusException` | 400 | Неправильный переход статуса |
| `AppValidationException` | 400 | Ошибка валидации входных данных |
| `ReportNotFoundException` | 404 | Отчет не найден |
| `MaxRetryCountExceededException` | 409 | Превышено количество попыток |
| `MessageBusException` | 503 | Ошибка RabbitMQ |
| `DatabaseException` | 503 | Ошибка PostgreSQL |

## Структура базы данных

### Таблица `report_requests`

| Колонка | Тип | Описание |
|---------|-----|----------|
| `id` | UUID | Первичный ключ |
| `product_id` | int | ID товара |
| `order_id` | int | ID оформления |
| `period_from` | timestamptz | Начало периода |
| `period_to` | timestamptz | Конец периода |
| `status` | int | 0=Pending, 1=Processing, 2=Completed, 3=Failed |
| `created_at` | timestamptz | Время создания |
| `processed_at` | timestamptz | Время обработки |
| `retry_count` | int | Количество попыток |
| `error_message` | varchar(1000) | Сообщение об ошибке |

### Таблица `report_results`

| Колонка | Тип | Описание |
|---------|-----|----------|
| `request_id` | UUID | Внешний ключ к `report_requests` |
| `ratio` | numeric(10,4) | Рацио просмотров/оплат |
| `payment_count` | int | Количество оплат |
| `calculated_at` | timestamptz | Время вычисления |

## Разработчик
Круглова Анастасия
