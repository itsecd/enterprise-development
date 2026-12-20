# Автосервис. Лабораторная работа 5

Вариант 42. Клиент на Blazor WebAssembly подключён к REST API лабораторной работы 4. API на ASP.NET Core и .NET 10 хранит данные в Microsoft SQL Server 2022 через EF Core 10. Aspire 13.6.5 управляет запуском SQL Server, RabbitMQ, миграций, API, генератора и веб-клиента.

## Состав работы

На странице `/orders` доступен список заказов с поиском и фильтром по статусу. Из списка можно открыть карточку, посмотреть участников и стоимость работ, изменить даты приёма и выдачи. Даты отображаются в UTC. Пустая дата выдачи переводит заказ в статус «В работе».

На странице `/cars` можно найти автомобиль по госномеру, марке, модели или имени владельца. Страница `/analytics` показывает пять отчётов из задания и позволяет менять их параметры.

## Скриншоты

![Список заказов с поиском и фильтром по статусу](docs/images/lab5-orders.png)

<details>
<summary>Автомобили, карточка заказа и отчёты</summary>

![Справочник автомобилей и их владельцев](docs/images/lab5-cars.png)

![Карточка заказа с формой редактирования дат и стоимостью работ](docs/images/lab5-order.png)

![Аналитика с отчётом по популярным работам](docs/images/lab5-analytics.png)

</details>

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
| `AutoService.Messaging` | Приём заказов из RabbitMQ и передача в сервис заказов. |
| `AutoService.Generator` | Генерация заказов на Bogus. Ссылка из решения только на `AutoService.Contracts`. |
| `AutoService.Web.Client` | Blazor WebAssembly. Страницы заказов, автомобилей и отчётов. |
| `AutoService.Web` | Раздача файлов клиента и перенаправление запросов `/api/*` в API через YARP. |
| `AutoService.AppHost` | Оркестрация SQL Server, RabbitMQ, миграций, API, генератора и веб-клиента. |

`Api → Application → Domain` и `Persistence → Domain`. Проекты API и Application используют `Contracts`. Сервис заказов можно вызвать через `IOrderService` из контроллера или обработчика сообщений.

Все HTTP-операции логируются с методом, маршрутом, кодом ответа, длительностью и идентификатором запроса. Ошибки проверки данных, отсутствующие записи и конфликты возвращаются в формате Problem Details.

## Запуск

Требуются SDK .NET 10 и запущенный Docker с поддержкой Linux-контейнеров.

```sh
dotnet run --project AutoService.AppHost
```

Откройте ссылку Aspire Dashboard из консоли. Ресурсы запускаются в следующем порядке.

1. `sql` и `rabbitmq` запускают SQL Server и RabbitMQ с постоянными томами Docker.
2. `autoservice-migrator` ждёт готовности базы и применяет миграции. `CreateAutoServiceSchema` создаёт таблицы и связи. `SeedAutoServiceData` добавляет 11 автомобилей, 10 клиентов, 10 механиков, 10 видов работ и 17 заказов.
3. `autoservice-api` ждёт брокер и успешное завершение миграций. Приём заказов начинается после подписки на очередь.
4. `autoservice-generator` ждёт готовности API, загружает автомобили, механиков и виды работ, публикует заказы и завершает работу.

5. `autoservice-web` также ждёт готовности API. Откройте его HTTP-адрес из Dashboard, чтобы перейти к списку заказов.

Aspire назначает веб-серверу порт через `.WithHttpEndpoint(name: "http")` и передаёт адрес API через `Api__BaseAddress`. Браузер обращается к веб-серверу по тому же адресу, по которому загрузил клиент. Готовность веб-сервера проверяется по пути `/health`. [Разбор настройки в PR #261](https://github.com/itsecd/enterprise-development/pull/261#discussion_r4916559300)

У ресурса `autoservice-api` указан адрес API. Интерактивная документация в режиме разработки доступна по пути `/scalar/v1`, JSON-спецификация — по пути `/openapi/v1.json`. Готовность API можно проверить по пути `/health`.

EF Core записывает применённые миграции в `__EFMigrationsHistory`. Повторный запуск приложения миграций использует эту историю, поэтому начальные записи добавляются один раз. Постоянный том хранит данные между перезапусками AppHost.

### Генерация и очередь

По умолчанию генератор публикует пять заказов. Количество задаётся при запуске AppHost:

```sh
dotnet run --project AutoService.AppHost -- --Generator:OrderCount=10
```

Для повторной генерации запустите ресурс `autoservice-generator` снова в Aspire Dashboard. Результат доступен в `GET /api/orders` или в Scalar. Состояние очередей можно проверить в RabbitMQ Management по ссылке ресурса `rabbitmq`.

```mermaid
flowchart LR
    G[Bogus-генератор] -->|Справочники REST| API[API автосервиса]
    G -->|JSON заказа| Q[Очередь RabbitMQ]
    Q --> C[Обработчик заказов]
    C -->|Заказ и идентификатор сообщения| DB[(SQL Server)]
    C -->|Отклонённое сообщение| DLQ[Очередь отклонённых]
```

Генератор повторяет подключение и публикацию при временных сбоях и ждёт подтверждения брокера. Сервер подтверждает доставку после сохранения заказа. Заказ и отметка с идентификатором сообщения записываются одной операцией EF Core. При повторной доставке сервер находит отметку и подтверждает сообщение без создания ещё одного заказа. Некорректные контракты и сообщения, обработка которых исчерпала повторы, направляются в `autoservice.orders.v1.rejected`. Основная очередь называется `autoservice.orders.v1`.

### Запуск с существующим SQL Server и RabbitMQ

Задайте `ConnectionStrings__autoservice` для базы и `ConnectionStrings__rabbitmq` для брокера. Сначала примените миграции, затем запустите сервер:

```sh
dotnet run --project AutoService.Migrator
dotnet run --project AutoService.Host --launch-profile http
Api__BaseAddress=http://localhost:5163 dotnet run --project AutoService.Web
```

Запустите генератор в отдельном терминале с той же строкой подключения к RabbitMQ. Передайте адрес работающего API через `Generator__ApiUrl` и при необходимости задайте `Generator__OrderCount`.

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

Веб-клиент сохраняет даты через `PATCH /api/orders/{id}/dates`. Запрос передаёт `receiptDate` и `issueDate` и изменяет два поля заказа. Сервер проверяет, что выдача происходит в момент приёма или позже.

| Отчёт | Пример запроса |
| --- | --- |
| Механики по виду работ | `GET /api/reports/work-types/5/mechanics` |
| Уникальные клиенты механика по ФИО | `GET /api/reports/mechanics/1/clients` |
| Повторные обращения за месяц | `GET /api/reports/repeat-clients?referenceDate=2026-09-30T00:00:00Z` |
| Стоимость работ в заказе | `GET /api/reports/orders/4/cost` |
| Пять самых частых видов работ | `GET /api/reports/work-types/top` |

Отчёт о повторных обращениях включает обе границы месячного периода и считает заказы клиентов с двумя или более обращениями за этот период. Если дата пропущена, используется текущий момент UTC. При равной частоте работ используется порядок по идентификатору вида работ.

## Проверки

Для установки Chromium для браузерных тестов нужен Node.js.

```sh
dotnet build AutoService.slnx
node AutoService.IntegrationTests/bin/Debug/net10.0/.playwright/package/cli.js install --only-shell chromium
dotnet test AutoService.slnx --no-build
dotnet tool restore
dotnet ef migrations has-pending-model-changes --project AutoService.Persistence
```

`AutoService.Tests` проверяет эталонные результаты LINQ-запросов и правила сервиса заказов через подставные репозитории без HTTP и SQL Server. `AutoService.IntegrationTests` запускает отдельный SQL Server через Aspire и проверяет миграции, перезапуск API, CRUD, отчёты и маршруты документации. Сквозные тесты запускают Bogus-генератор через Aspire и проверяют доставку, импорт, обработку дублей и очередь отклонённых сообщений на реальном RabbitMQ. Chromium проверяет работу клиента на порту Aspire, сохранение дат и пять отчётов. GitHub Actions запускает тесты и сохраняет скриншоты.

[Требования курса](https://github.com/itsecd/enterprise-development)
[Список вариантов](https://docs.google.com/document/d/1Gn70MbwrJ7gJxTkafr5xWAzxEY9B9y2cP1e2-jzsF-8/edit)
