# Служба доставки еды · лабораторная работа № 4

Лабораторная работа «Инфраструктура» по дисциплине
«Разработка корпоративных приложений». Цель работы — организовать
взаимодействие отдельного приложения генерации данных с сервером
посредством брокера сообщений.

| Вариант | Предметная область | База данных | Брокер сообщений |
| --- | --- | --- | --- |
| 9 | Служба доставки еды | PostgreSQL | Apache Kafka |

В предметной области основным генерируемым контрактом является
заказ на доставку еды. Он содержит идентификаторы клиента,
ресторана и выбранных блюд, время создания и доставки заказа.

REST API поддерживает работу с клиентами, ресторанами, блюдами,
категориями блюд и заказами, а также выполнение аналитических
запросов.

Сервер реализован на ASP.NET Core и .NET 10.
Для работы с PostgreSQL используется Entity Framework Core.
Оркестрация компонентов выполняется через .NET Aspire 13.6.5,
генерация данных — с помощью библиотеки Bogus.

## Структура решения

```text
EnterpriseDevelopment.Domain.slnx
├── .github/
│   └── workflows/
│       └── dotnet.yml                    — сборка и запуск тестов
│
├── docs/
│   ├── aspire-dashboard.png              — Aspire Dashboard
│   └── scalar-api.png                    — документация REST API
│
├── src/
│   ├── EnterpriseDevelopment.Domain/    — доменная модель
│   │   ├── Entities/                     — Client, Restaurant, Dish,
│   │   │                                   DishCategory, Order
│   │   └── DataSeeder.cs                — начальные данные
│   │
│   ├── EnterpriseDevelopment.Contracts/ — контракты приложения
│   │   └── DTOs/
│   │       ├── Analytics/                — результаты аналитики
│   │       ├── Categories/               — DTO категорий
│   │       ├── Clients/                  — DTO клиентов
│   │       ├── Dishes/                   — DTO блюд
│   │       ├── Restaurants/             — DTO ресторанов
│   │       └── Orders/
│   │           ├── CreateOrderDto.cs     — создание заказа
│   │           ├── GenerationCatalogDto.cs
│   │           │                         — каталог для генератора
│   │           ├── OrderDto.cs           — данные заказа
│   │           └── UpdateOrderDto.cs     — изменение заказа
│   │
│   ├── EnterpriseDevelopment.Application/
│   │   ├── Interfaces/                  — интерфейсы сервисов
│   │   ├── Repositories/                — интерфейсы репозиториев
│   │   ├── Exceptions/                  — прикладные исключения
│   │   └── Services/                    — CRUD и аналитические запросы
│   │
│   ├── EnterpriseDevelopment.Infrastructure/
│   │   ├── Repositories/                — InMemory-репозитории
│   │   └── Storage/                     — хранилище в памяти
│   │
│   ├── EnterpriseDevelopment.Infrastructure.EFCore/
│   │   ├── Migrations/                  — миграции PostgreSQL
│   │   └── Persistence/
│   │       ├── ApplicationDbContext.cs  — контекст базы данных
│   │       ├── EFRepository.cs           — базовый EF-репозиторий
│   │       └── OrderItem.cs              — позиция заказа
│   │
│   ├── EnterpriseDevelopment.Api/       — ASP.NET Core Web API
│   │   ├── Controllers/                  — REST-контроллеры
│   │   ├── Exceptions/                   — обработка исключений
│   │   ├── BackgroundServices/
│   │   │   ├── CatalogPublisher.cs      — публикация каталога
│   │   │   └── KafkaOrderConsumer.cs    — получение заказов
│   │   ├── Options/                      — настройки Kafka
│   │   ├── appsettings.json             — конфигурация API
│   │   └── Program.cs                    — регистрация и запуск API
│   │
│   ├── EnterpriseDevelopment.Generator/ — генератор заказов
│   │   ├── Options/
│   │   │   ├── OrderGenerationOptions.cs
│   │   │   ├── KafkaOptions.cs
│   │   │   └── CatalogSubscriptionOptions.cs
│   │   ├── Services/
│   │   │   ├── OrderGenerator.cs         — генерация через Bogus
│   │   │   ├── KafkaOrderProducer.cs     — отправка заказов
│   │   │   ├── KafkaCatalogReader.cs     — получение каталога
│   │   │   └── OrderGenerationWorker.cs  — цикл генерации
│   │   ├── appsettings.json             — настройки генератора
│   │   └── Program.cs                    — конфигурация и запуск
│   │
│   ├── EnterpriseDevelopment.ServiceDefaults/
│   │   └── Extensions.cs                — телеметрия и health checks
│   │
│   ├── EnterpriseDevelopment.Application.Tests/
│   │                                     — тесты сервисного слоя
│   │
│   └── EnterpriseDevelopment.AppHost/   — оркестрация .NET Aspire
│       ├── Properties/
│       │   └── launchSettings.json      — профили запуска
│       └── AppHost.cs                    — PostgreSQL, Kafka,
│                                           API и генератор
│
└── tests/
    ├── EnterpriseDevelopment.Domain.Tests/
    │                                     — тесты доменной модели
    ├── EnterpriseDevelopment.Generator.Tests/
    │                                     — тесты генератора
    ├── EnterpriseDevelopment.Api.Tests/
    │                                     — тесты обработки сообщений
    └── EnterpriseDevelopment.Integration.Tests/
        ├── AspireFixture.cs              — запуск и остановка Aspire
        └── OrderGenerationTests.cs       — интеграционные сценарии
```

## Как проходит генерация заказа

1. **Aspire** запускает контейнеры PostgreSQL и Apache Kafka.
   API дожидается готовности ресурсов и применяет миграции.
   При первом запуске база данных заполняется начальными данными.

2. **ASP.NET Core API** получает актуальные данные о клиентах,
   ресторанах и блюдах. Каталог сериализуется в JSON и
   публикуется в Kafka-топик `generation-catalog`.

3. **EnterpriseDevelopment.Generator** получает актуальный каталог.
   С помощью Bogus выбираются клиент, ресторан и блюда,
   принадлежащие этому ресторану. Формируются время создания
   заказа и время доставки.

4. **Kafka Producer** отправляет сгенерированные контракты
   `CreateOrderDto` в топик `generated-orders`.
   Генератор ожидает подтверждения доставки каждого сообщения.
   При временной недоступности брокера выполняются повторные
   попытки подключения и отправки.

5. **Kafka Consumer** получает сообщения из топика,
   десериализует их и передаёт существующему `OrderService`.
   Сервис проверяет корректность данных и сохраняет заказ
   вместе с его позициями в PostgreSQL.

6. **Подтверждение обработки** выполняется после успешного
   сохранения заказа. Некорректные сообщения отклоняются
   с записью причины в журнал. При временной ошибке сохранения
   выполняются повторные попытки обработки.

Генератор не обращается напрямую к базе данных и использует
библиотеку контрактов и общие инфраструктурные настройки
ServiceDefaults.

В варианте № 9 транспортом является Apache Kafka,
поэтому требование потоковой передачи gRPC не применяется.

Доставка сообщений осуществляется по принципу at-least-once.
При сбое между сохранением заказа и подтверждением Kafka offset
возможна повторная обработка сообщения.

### Схема взаимодействия компонентов

```mermaid
flowchart TD
    DB[(PostgreSQL)]
    API[ASP.NET Core API]
    Catalog[Kafka: generation-catalog]
    Generator[Generator / Bogus]
    Orders[Kafka: generated-orders]

    DB -->|Клиенты, рестораны, блюда| API
    API -->|Публикация каталога| Catalog
    Catalog -->|Актуальный каталог| Generator
    Generator -->|CreateOrderDto| Orders
    Orders -->|Получение заказов| API
    API -->|Сохранение заказов| DB
```

### Настройки генератора

Параметры генерации задаются в `appsettings.json`
и передаются через `IOptions`.

| Параметр | По умолчанию | Назначение |
| --- | --- | --- |
| Количество пакетов | 3 | Количество генерируемых пакетов |
| Размер пакета | 5 | Количество заказов в пакете |
| Задержка между пакетами | 1000 мс | Интервал между отправками |
| Максимальное количество блюд | 3 | Количество уникальных блюд в заказе |
| Минимальное время доставки | 15 мин | Нижняя граница времени доставки |
| Максимальное время доставки | 60 мин | Верхняя граница времени доставки |
| Ожидание каталога | 60 с | Максимальное время получения каталога |
| Интервал публикации каталога | 2000 мс | Период обновления каталога сервером |
| `ConnectionStrings__kafka` | Передаётся Aspire | Адрес брокера Kafka |

По умолчанию за один запуск генератора создаётся 15 заказов.
После отправки всех пакетов генерация завершается.

## Запуск приложения

Для запуска необходимы:

- .NET 10 SDK;
- Docker Desktop;
- Visual Studio с поддержкой .NET Aspire.

1. Запустить Docker Desktop.
2. Открыть решение `EnterpriseDevelopment.Domain.slnx`.
3. Назначить `EnterpriseDevelopment.AppHost` запускаемым проектом.
4. Выбрать профиль `http` и запустить приложение.
5. Открыть Aspire Dashboard.

PostgreSQL, Apache Kafka, API и генератор запускаются
автоматически через Aspire.

Скриншоты приложения — [Aspire Dashboard](docs/aspire-dashboard.png)
и [документация API в Scalar](docs/scalar-api.png).

Для лабораторной работы № 4 используется отдельная база данных
`fooddeliverydb_lab4`.

Имена таблиц и столбцов задаёт `NpgsqlSnakeCaseNameTranslator`
в контексте EF Core. Миграция `UseSnakeCase` переименовывает существующие
таблицы и столбцы. Служебная таблица `__EFMigrationsHistory` сохраняет
стандартное имя EF Core.

### Миграции PostgreSQL

При запуске в режиме Development API автоматически применяет миграции.
Для команд ниже нужен `dotnet-ef` версии 10.x. Фабрика контекста и пакет
`Microsoft.EntityFrameworkCore.Design` находятся в проекте EF Core.
Выполняйте команды из корня репозитория.

Проверка соответствия модели последней миграции:

```powershell
dotnet ef migrations has-pending-model-changes --project src/EnterpriseDevelopment.Infrastructure.EFCore
```

Для создания следующей миграции после изменения модели замените
`MigrationName` её именем. Миграция `UseSnakeCase` уже есть в проекте.

```powershell
dotnet ef migrations add MigrationName --project src/EnterpriseDevelopment.Infrastructure.EFCore
```

## Тестирование

Для автоматического тестирования используется xUnit v3.

Запуск модульных тестов:

```powershell
dotnet test EnterpriseDevelopment.Domain.slnx --filter "Category!=Integration"
```

Запуск интеграционных тестов при работающем Docker:

```powershell
$env:RUN_ASPIRE_INTEGRATION_TESTS = "1"
dotnet test tests/EnterpriseDevelopment.Integration.Tests
```

Без `RUN_ASPIRE_INTEGRATION_TESTS=1` интеграционные тесты пропускаются.

`AspireFixture` запускает AppHost один раз на класс тестов,
ожидает готовности ресурсов и освобождает их после выполнения тестов.
PostgreSQL использует временную базу `fooddeliverydb_test` без рабочего тома.
Отдельные тесты проверяют миграции, каталог в REST API и публикацию в Kafka.
Только сценарий генерации запускает и перезапускает генератор.
Он проверяет по 15 новых заказов за каждый запуск и состав их позиций.

Автоматическая сборка и запуск модульных тестов
выполняются через GitHub Actions.

