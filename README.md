# Лабораторная работа №3

## Вариант 25 — служба доставки еды

REST API на .NET 10 хранит данные в PostgreSQL через EF Core и Npgsql. Репозитории выполняют запросы, а сервисы и контроллеры передают токен отмены HTTP-запроса по всей цепочке.

## Запуск через Aspire

Нужны .NET SDK 10 и запущенный Docker или Podman. Для Podman задайте переменную окружения `ASPIRE_CONTAINER_RUNTIME=podman`. Для HTTPS-панели Aspire на локальной машине можно добавить доверие к сертификату командой `dotnet dev-certs https --trust`.

```bash
dotnet run --project src/FoodDelivery.AppHost
```

В панели Aspire откройте ресурс `food-delivery-api`. По адресу ресурса доступны `/swagger` и документ `/openapi/v1.json`. AppHost запускает PostgreSQL с постоянным томом, передаёт API строку подключения и ждёт готовности базы.

## Миграции и отдельный запуск API

Миграция `InitialCreate` создаёт таблицы, внешние ключи и индексы. `SeedInitialData` заполняет таблицы данными из второй лабораторной. При запуске API применяет обе миграции к пустой базе и затем применяет только новые миграции.

Для запуска API с уже запущенным PostgreSQL задайте `ConnectionStrings__FoodDelivery` со строкой подключения Npgsql. Если строка отсутствует или пуста, API завершится с ошибкой. Команда запуска:

```bash
dotnet run --project src/FoodDelivery.Api
```

Для просмотра миграций и генерации SQL без подключения к БД:

```bash
dotnet tool restore
dotnet ef migrations script --idempotent --project src/FoodDelivery.Infrastructure --startup-project src/FoodDelivery.Infrastructure
```

`dotnet test` запускает тесты. Тесты сервисов используют отдельную временную БД SQLite для каждого теста.

## Структура проекта

- `FoodDelivery.Domain` — сущности и начальные данные.
- `FoodDelivery.Contracts` — DTO для запросов и ответов API.
- `FoodDelivery.Application` — сервисы, аналитика и интерфейсы репозиториев.
- `FoodDelivery.Infrastructure` — репозитории PostgreSQL, контекст EF Core и миграции.
- `FoodDelivery.Api` — контроллеры, обработка ошибок и логирование запросов.
- `FoodDelivery.AppHost` — запуск PostgreSQL и API через Aspire.

## CRUD

Для каждой сущности доступны запросы `GET` (список), `GET /{id}`, `POST`, `PUT /{id}`, `DELETE /{id}`:

- `/api/clients` — клиенты;
- `/api/restaurants` — рестораны;
- `/api/categories` — категории блюд;
- `/api/dishes` — блюда;
- `/api/orders` — заказы;
- `/api/order-items` — позиции заказов.

Тела `POST` и `PUT` передаются в JSON. Идентификатор при создании назначается сервером; при изменении используется идентификатор из адреса. Связи задаются через идентификаторы: например, для блюда — `categoryId` и `restaurantId`, для заказа — `clientId` и `restaurantId`, для позиции — `orderId` и `dishId`. Удалить сущность, на которую есть ссылки, нельзя: сервер вернёт `409 Conflict`. Если сущность не найдена, возвращается `404 Not Found`; при неверных данных или ссылках — `400 Bad Request`.

Пример создания клиента:

```bash
curl -X POST http://localhost:5000/api/clients -H "Content-Type: application/json" -d '{"fullName":"Иван Иванов","phoneNumber":"123","deliveryAddress":"ул. Лесная, 1"}'
```

## Аналитические запросы

- `GET /api/analytics/top-restaurants` — пять ресторанов с наибольшим количеством заказов;
- `GET /api/analytics/fastest-orders` — все заказы с минимальным временем доставки;
- `GET /api/analytics/restaurants/{id}/clients` — уникальные клиенты ресторана, отсортированные по ФИО;
- `GET /api/analytics/category-statistics?start=2026-02-01T00:00:00Z&end=2026-05-01T00:00:00Z` — количество, средняя и общая сумма заказов по категориям за период; начало включено, конец исключён;
- `GET /api/analytics/top-clients` — клиенты с максимальной суммой заказов, включая совпадения.

В статистике категорий заказ учитывается один раз для каждой категории, блюда которой он содержит. Сумма заказа учитывается целиком, как в запросе первой лабораторной работы.
