# Разработка корпоративных приложений — FoodDelivery (.NET 10)

Серверное приложение единой службы доставки еды на базе **ASP.NET Core Web API**, **Entity Framework Core (MS SQL Server)**, **.NET Aspire** и **gRPC (Server Streaming)**.  
Вариант: **26**.

---

## Архитектура решения

| Проект | Назначение |
|---|---|
| `FoodDelivery.Domain` | Доменные сущности (`Category`, `Client`, `Restaurant`, `Dish`, `Order`, `OrderItem`) с разметкой EF Core (схема `food_delivery`), асинхронные контракты репозиториев (`IRepository`, `IOrderRepository`) и сидер данных `DataSeeder` |
| `FoodDelivery.Application.Contracts` | Контракты асинхронных CRUD- и аналитических сервисов (`IApplicationService`, `IAnalyticsService`), входные DTO с валидацией `DataAnnotations`, выходные DTO и Protobuf-контракт `Protos/Orders.proto` (`OrderGrpcService`) |
| `FoodDelivery.Application` | Прикладные асинхронные сервисы (`CategoryService`, `ClientService`, `RestaurantService`, `DishService`, `OrderService` с пакетным приёмом и валидацией `ReceiveOrdersAsync`, `AnalyticsService`) и конфигурация маппинга `Mapster` |
| `FoodDelivery.Infrastructure.InMemory` | Потокобезопасные асинхронные in-memory репозитории поверх `DataSeeder` |
| `FoodDelivery.Infrastructure.EfCore` | Слой персистентности на Entity Framework Core + MS SQL Server: `FoodDeliveryDbContext`, сидирование через `HasData`, EF Core-репозитории и миграция `InitialCreate` |
| `FoodDelivery.Api` | Тонкие ASP.NET Core Web API контроллеры со структурированным логированием (`ILogger<T>`), глобальный обработчик ошибок (`ApiExceptionHandler` -> `ProblemDetails`: `400`/`404`/`409`), OpenAPI + Scalar, фоновый gRPC-клиент (`FoodDeliveryGrpcClient`), автоприменение миграций в `Development` |
| `FoodDelivery.Generator` | Библиотека генерации синтетических заказов на базе `Bogus` (`OrderGenerator`) с частью намеренно невалидных записей для проверки серверной валидации |
| `FoodDelivery.Generator.Grpc` | gRPC-сервер потоковой генерации заказов (`FoodDeliveryGrpcServer`, Server Streaming) по HTTP/2 |
| `aspire/FoodDelivery.AppHost` | Оркестратор `.NET Aspire`: контейнер MS SQL Server (порт `2433`, БД `food-delivery-db`), `FoodDelivery.Generator.Grpc` и `FoodDelivery.Api` |
| `aspire/FoodDelivery.ServiceDefaults` | Общие настройки Aspire: OpenTelemetry (логи, метрики, трассировка), HealthChecks (`/health`, `/alive`), Service Discovery и Resilience |
| `FoodDelivery.Tests` | Модульные тесты (xUnit v3) аналитических LINQ-запросов 1-й лабораторной работы |

---

## Модель данных (схема `food_delivery`)

- `categories` (`Category`) — справочник категорий блюд
- `clients` (`Client`) — клиенты службы доставки
- `restaurants` (`Restaurant`) — рестораны-партнёры
- `dishes` (`Dish`) — блюда меню (`category_id` -> `categories.id`, `DeleteBehavior.Restrict`)
- `orders` (`Order`) — заказы (`client_id` -> `clients.id`, `restaurant_id` -> `restaurants.id`, `DeleteBehavior.Restrict`; `TotalAmount` вычисляется на лету и помечен `[NotMapped]`)
- `order_items` (`OrderItem`) — позиции заказов (`order_id` -> `orders.id` с каскадным удалением, `dish_id` -> `dishes.id` с `DeleteBehavior.Restrict`)

---

## Потоковая генерация и приём заказов по gRPC

- **Контракт**: `OrderGrpcService.GetOrdersStream(google.protobuf.Empty) returns (stream OrdersBatchResponse)` (`FoodDelivery.Application.Contracts/Protos/Orders.proto`).
- **Генератор (`FoodDelivery.Generator.Grpc`)**: читает `Generator:BatchSize` (по умолчанию `10`), `Generator:PayloadLimit` (`50`), `Generator:WaitTime` (`1` сек.), отправляет батчи с флагом `IsFinal = true` в последнем пакете.
- **Приёмник (`FoodDelivery.Api`)**: активируется при `BusType = "gRPC"`, читает серверный стрим через `FoodDeliveryGrpcClient` (`BackgroundService`), валидирует заказы в `OrderService.ReceiveOrdersAsync` (невалидные отсеиваются с `LogWarning`, валидные сохраняются в БД, итог пишется в `LogInformation`), при сбое сети делает повтор через 5 секунд.

---

## REST API эндпоинты

### CRUD (`GET`, `GET /{id}`, `POST`, `PUT /{id}`, `DELETE /{id}`)
- `/api/categories` — управление категориями блюд
- `/api/clients` — управление клиентами
- `/api/restaurants` — управление ресторанами
- `/api/dishes` — управление блюдами
- `/api/orders` — управление заказами

### Аналитика
- `GET /api/analytics/top-restaurants` — топ-5 ресторанов по количеству заказов
- `GET /api/analytics/fastest-orders` — заказы с минимальным временем доставки
- `GET /api/analytics/restaurants/{restaurantId}/clients` — клиенты выбранного ресторана, упорядоченные по ФИО
- `GET /api/analytics/category-summary?startDate=...&endDate=...` — сводная статистика по категориям блюд за период
- `GET /api/analytics/top-spending-clients` — клиенты с наибольшей общей суммой заказов

### Служебные эндпоинты (в `Development`)
- `/scalar` — интерактивная документация OpenAPI (Scalar)
- `/health`, `/alive` — проверки работоспособности (Aspire HealthChecks)

---

## Сборка, тесты и запуск

```powershell
# Сборка всего решения (0 ошибок, 0 предупреждений)
dotnet build FoodDelivery.slnx --configuration Release

# Запуск юнит-тестов
dotnet test FoodDelivery.slnx --configuration Release

# Запуск через .NET Aspire (MS SQL Server + Generator.Grpc + FoodDelivery.Api)
dotnet run --project aspire/FoodDelivery.AppHost
```
