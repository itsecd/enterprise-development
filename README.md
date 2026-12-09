# Автосервис. Лабораторная работа 3

Вариант 42. REST API на ASP.NET Core и .NET 10 хранит данные в Microsoft SQL Server 2022 через EF Core 10. Aspire 13.6.5 запускает API и базу данных, передаёт строку подключения и ожидает готовности SQL Server. Эта версия Aspire содержит исправления безопасности для AppHost и Dashboard.

## Запуск

Требуются SDK .NET 10 и запущенный Docker с поддержкой Linux-контейнеров.

```sh
dotnet run --project AutoService.AppHost
```

Откройте ссылку Aspire Dashboard из консоли. У ресурса `autoservice-api` указан адрес API. Документ OpenAPI доступен по пути `/openapi/v1.json`, проверка готовности — по пути `/health`.

При первом запуске API применяет две миграции. `CreateAutoServiceSchema` создаёт таблицы и связи. `SeedAutoServiceData` добавляет 11 автомобилей, 10 клиентов, 10 механиков, 10 видов работ и 17 заказов. SQL Server использует том Docker, а EF Core записывает применённые миграции в `__EFMigrationsHistory`. Данные сохраняются между перезапусками.

## Модель данных

```mermaid
erDiagram
    Clients ||--o{ Cars : owns
    Clients ||--o{ Orders : requests
    Cars ||--o{ Orders : receives
    Mechanics ||--o{ Orders : handles
    Orders ||--|{ OrderWorkTypes : includes
    WorkTypes ||--o{ OrderWorkTypes : describes
```

Владелец задаётся при создании автомобиля. Составной внешний ключ заказа связывает автомобиль с его владельцем. Удаление записи, на которую ссылается заказ, возвращает HTTP 409. Удаление заказа удаляет его строки из таблицы связи.

## REST API

| Сущность | Коллекция |
| --- | --- |
| Клиенты | `/api/clients` |
| Автомобили | `/api/cars` |
| Механики | `/api/mechanics` |
| Виды работ | `/api/work-types` |
| Заказы | `/api/orders` |

`GET` и `POST` работают с коллекцией. `GET`, `PUT` и `DELETE` по адресу `/{id}` читают, обновляют и удаляют запись. Фильтр `GET /api/cars?clientId=1` показывает автомобили клиента. Продолжительность работ указывается в минутах. Даты заказов передаются в ISO 8601 и хранятся в UTC.

| Отчёт | Пример запроса |
| --- | --- |
| Механики по виду работ | `GET /api/reports/work-types/5/mechanics` |
| Уникальные клиенты механика по ФИО | `GET /api/reports/mechanics/1/clients` |
| Повторные обращения за месяц | `GET /api/reports/repeat-clients?referenceDate=2026-09-30T00:00:00Z` |
| Стоимость работ в заказе | `GET /api/reports/orders/4/cost` |
| Пять самых частых видов работ | `GET /api/reports/work-types/top` |

Отчёт о повторных обращениях включает обе границы месячного периода и считает заказы клиентов с двумя или более обращениями за этот период. Если дата пропущена, используется текущий момент UTC. При равной частоте работ используется порядок по идентификатору вида работ.

## Проверки

```sh
dotnet test AutoService.slnx
dotnet tool restore
dotnet ef migrations has-pending-model-changes --project AutoService.Persistence
```

`AutoService.Tests` проверяет эталонные результаты LINQ-запросов для доменной модели. `AutoService.IntegrationTests` запускает отдельный SQL Server через Aspire и проверяет данные миграций, все пять отчётов, CRUD и ограничения связей через HTTP. GitHub Actions запускает тесты при обновлении pull request.

[Требования курса](https://github.com/itsecd/enterprise-development)
[Список вариантов](https://docs.google.com/document/d/1Gn70MbwrJ7gJxTkafr5xWAzxEY9B9y2cP1e2-jzsF-8/edit)
