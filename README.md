# Автосервис. Лабораторные работы 2 и 3

Вариант 42. REST API на ASP.NET Core и .NET 10 хранит данные в Microsoft SQL Server 2022 через EF Core 10. Aspire 13.6.5 запускает SQL Server, приложение миграций и API, передавая им строку подключения. Эта версия Aspire содержит исправления безопасности для AppHost и Dashboard.

## Состав работы

В лабораторной работе 2 реализованы REST API с CRUD для пяти сущностей и пять аналитических отчётов. В лабораторной работе 3 тот же API работает с SQL Server. EF Core применяет миграции схемы и данных, а Aspire управляет запуском. Публикация заказов через RabbitMQ относится к лабораторной работе 4.

## Архитектура

| Проект | Ответственность |
| --- | --- |
| `AutoService.Contracts` | Публичные DTO и коды специализаций. Каждый тип в отдельном файле. Проект можно использовать в обработчике сообщений. |
| `AutoService.Domain` | Доменные сущности, интерфейсы репозиториев и единицы работы. |
| `AutoService.Application` | Интерфейсы и реализации сервисов. Проверка связей и дат заказа, преобразование между сущностями и DTO, вызовы репозиториев. |
| `AutoService.Persistence` | Репозитории SQL Server, отдельные конфигурации EF Core для сущностей и миграции. |
| `AutoService.Api` | Контроллеры, документация OpenAPI и Scalar, логирование HTTP-операций и обработка ошибок. |
| `AutoService.Host` | Регистрация сервисов и инфраструктуры при запуске API. |
| `AutoService.Migrator` | Однократное применение миграций перед запуском API. |
| `AutoService.AppHost` | Оркестрация SQL Server, приложения миграций и Host. |

`Api → Application → Domain` и `Persistence → Domain`. Проекты API и Application используют `Contracts`. Сервис заказов можно вызвать через `IOrderService` из контроллера или обработчика сообщений.

Все HTTP-операции логируются с методом, маршрутом, кодом ответа, длительностью и идентификатором запроса. Ошибки проверки данных, отсутствующие записи и конфликты возвращаются в формате Problem Details.

## Запуск

Требуются SDK .NET 10 и запущенный Docker с поддержкой Linux-контейнеров.

```sh
dotnet run --project AutoService.AppHost
```

Откройте ссылку Aspire Dashboard из консоли. Ресурсы запускаются в следующем порядке:

1. `sql` запускает SQL Server с постоянным томом Docker.
2. `autoservice-migrator` ждёт готовности базы и применяет миграции. `CreateAutoServiceSchema` создаёт таблицы и связи. `SeedAutoServiceData` добавляет 11 автомобилей, 10 клиентов, 10 механиков, 10 видов работ и 17 заказов.
3. `autoservice-api` запускается после успешного завершения миграций. При ошибке миграции API остаётся в ожидании.

У ресурса `autoservice-api` указан адрес API. Интерактивная документация в режиме разработки доступна по пути `/scalar/v1`, JSON-спецификация — по пути `/openapi/v1.json`. Готовность API можно проверить по пути `/health`.

EF Core записывает применённые миграции в `__EFMigrationsHistory`. Повторный запуск приложения миграций использует эту историю, поэтому начальные записи добавляются один раз. Постоянный том хранит данные между перезапусками AppHost.

### Запуск с существующим SQL Server

Задайте строку подключения через `ConnectionStrings__autoservice`. Выполните команды по порядку:

```sh
dotnet run --project AutoService.Migrator
dotnet run --project AutoService.Host --launch-profile http
```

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

Владелец задаётся при создании автомобиля. Составной внешний ключ заказа связывает автомобиль с его владельцем. Удаление записи, на которую ссылается заказ, возвращает HTTP 409. Удаление заказа удаляет его строки из таблицы связи. Отчёты читают данные SQL-запросами. Для сохранения изменений используется одна единица работы.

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

`AutoService.Tests` проверяет эталонные результаты LINQ-запросов и правила сервиса заказов через подставные репозитории без HTTP и SQL Server. `AutoService.IntegrationTests` запускает отдельный SQL Server через Aspire и проверяет запуск после миграций, повторное применение миграций, сохранность данных после перезапуска API, OpenAPI и Scalar, все пять отчётов, CRUD и ограничения связей. GitHub Actions запускает тесты при обновлении pull request.

[Требования курса](https://github.com/itsecd/enterprise-development)
[Список вариантов](https://docs.google.com/document/d/1Gn70MbwrJ7gJxTkafr5xWAzxEY9B9y2cP1e2-jzsF-8/edit)
