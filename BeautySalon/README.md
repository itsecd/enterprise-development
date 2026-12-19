# Лабораторная работа 4. «Инфраструктура» — салон красоты

**ФИО:** _Астафьев Вадим Алексеевич_  
**Группа:** _6411_  
**Вариант:** _2 — салон красоты, PostgreSQL, Kafka_

REST API на ASP.NET Core (.NET 10) для управления клиентами, мастерами, услугами и записями на приём, плюс аналитические запросы из первой лабораторной. Хранение данных — **PostgreSQL** через Entity Framework Core: схема и начальное заполнение создаются миграциями. Отдельный сервис на **Bogus** генерирует записи и публикует их в **Kafka**, после чего API валидирует и сохраняет их в базу. Система запускается через оркестратор **.NET Aspire**.

## Запуск

Требуется .NET SDK 10 и Docker (контейнеры PostgreSQL и Kafka запускает Aspire). Из корня репозитория:

```sh
cd BeautySalon
dotnet restore BeautySalon.slnx
dotnet run --project src/BeautySalon.AppHost
```

AppHost поднимает PostgreSQL и Kafka с постоянными томами, Kafka UI, сервис `beautysalon-api` и генератор `beautysalon-generator`. API применяет миграции (схема + сид), подписывается на топик `beautysalon.appointments` и сохраняет полученные записи. Документация API открывается через Scalar: `http://localhost:5000/scalar`, описание OpenAPI — `/openapi/v1.json` (только в среде `Development`).

![Scalar](docs/api.png)

## Архитектура

```
BeautySalon/BeautySalon.slnx
├── src/
│   ├── BeautySalon.Shared/                   общие перечисления (Gender, Category, Specialization)
│   ├── BeautySalon.Domain/                   сущности, сид, интерфейсы репозиториев
│   ├── BeautySalon.Contracts/                DTO (чтение / изменение) с валидацией, интерфейсы сервисов
│   ├── BeautySalon.Application/              сервисы, мапперы Domain ↔ DTO, исключения, аналитика
│   ├── BeautySalon.Infrastructure.InMemory/  репозитории поверх коллекций в памяти
│   ├── BeautySalon.Infrastructure.PostgreSQL/ DbContext, миграции (схема + сид), репозитории EF Core
│   ├── BeautySalon.Api/                      контроллеры, Kafka-консьюмер, обработчик исключений, Scalar
│   ├── BeautySalon.Generator/                отдельный Bogus-генератор и Kafka-продюсер
│   ├── BeautySalon.ServiceDefaults/          телеметрия и проверка готовности для Aspire
│   └── BeautySalon.AppHost/                  Aspire — запуск API, генератора, PostgreSQL и Kafka
└── tests/
    ├── BeautySalon.Tests/                    unit-тесты сервисов, аналитики и генератора
    └── BeautySalon.IntegrationTests/         сквозной тест Kafka → API → PostgreSQL
```

Зависимости направлены внутрь: Shared не знает ни о ком; Domain и Contracts знают только о Shared; Application знает о Domain и Contracts; Infrastructure.InMemory и Infrastructure.PostgreSQL — о Domain; Api — о Contracts, Application и Infrastructure (только для регистрации в DI); Generator ссылается только на Contracts и общий ServiceDefaults, но не на Domain, Application или реализации хранения; AppHost оркестрирует запуск. Контроллеры тонкие: принимают и возвращают DTO и вызывают сервисы. Сервисы бросают исключения (`NotFoundException`, `ReferenceNotFoundException`), которые в одном месте (`ApplicationExceptionHandler`) превращаются в ответы 404 и 400; неизвестные ошибки дают стандартный ответ 500 без текста исключения.

Хранилище выбирается конфигурацией `Storage:Provider` (`PostgreSQL` по умолчанию, `InMemory` — прежнее поведение лабораторной 2):

```csharp
var provider = builder.Configuration["Storage:Provider"] ?? "PostgreSQL";
```

При старте с PostgreSQL применяются неприменённые миграции (`Database.MigrateAsync()`), поэтому схема и начальные данные появляются автоматически.

### Генерация и Kafka

Генератор по умолчанию отправляет 20 записей с интервалом 5 секунд. Он выбирает клиентов, мастеров и услуги из начальных идентификаторов 1–10, назначает приёмы на следующие 31 день с шагом 30 минут и не создаёт накладок в расписании одного мастера. Настройки секции `Generator`: `Count`, `IntervalSeconds`, `RetryDelaySeconds`, `MessageTimeoutSeconds`, `Seed`, `ClientIds`, `MasterIds`, `ServiceIds` и `Topic`.

Продюсер включает идемпотентность Kafka и повторяет отправку после временных ошибок брокера. Консьюмер API повторяет подключение, проверяет JSON и DataAnnotations DTO, затем вызывает тот же `IAppointmentService`, что и REST API. Offset подтверждается после сохранения; повреждённые сообщения и записи с несуществующими связями пропускаются с записью в лог, а временные ошибки обработки вызывают повторное чтение.

Для Aspire доступны параметры `StartGenerator=false` (не запускать генератор), `UseKafkaUI=false` (не запускать панель Kafka) и `UseVolumes=false` (не создавать постоянные тома). Обычный запуск API без Aspire по-прежнему не требует Kafka: консьюмер включается параметром `Kafka:Enabled=true` и строкой подключения `ConnectionStrings:kafka`.

### Модель базы данных

Иерархия `Person` (TPC): у клиентов и мастеров общий абстрактный базовый класс, но в базе — отдельные таблицы `clients` и `masters` со всеми полями; идентификаторы клиентов и мастеров независимы (общая последовательность `PersonSequence`).

- `clients`, `masters` — люди салона; перечисления (`Gender`, `Specialization`) хранятся строками;
- `Services` — услуги: название, категория (строка), цена `numeric(10,2)`, длительность `interval`;
- `Appointments` — записи: внешние ключи `client_id`, `master_id`, `service_id` (удаление ограничено `Restrict`), дата-время приёма, признак постоянного клиента;
- уникальный индекс `ux_appointments_master_datetime` запрещает две записи одного мастера в одно время.

Миграции:

| Миграция | Содержимое |
| --- | --- |
| `InitialSchema` | Последовательность и таблицы с внешними ключами и индексами |
| `SeedSalon` | Первоначальное заполнение данными из сида первой лабораторной (по 10 клиентов, мастеров, услуг, записей) и сдвиг счётчиков за максимальный сидированный идентификатор |

## API

CRUD для `/clients`, `/masters`, `/services`, `/appointments`:

| Метод | Путь | Успех | Ошибки |
| --- | --- | --- | --- |
| GET | `/{resource}` | 200, список | — |
| GET | `/{resource}/{id}` | 200 | 404 |
| POST | `/{resource}` | 201 + `Location` | 400 |
| PUT | `/{resource}/{id}` | 200, обновлённый объект | 400, 404 |
| DELETE | `/{resource}/{id}` | 204 | 404 |

Идентификатор назначает база данных. Входные данные проверяются атрибутами валидации DTO. Запись на приём со ссылкой на несуществующего клиента, мастера или услугу даёт 400. Перечисления передаются строками (`"Female"`, `"NailArtist"`, `"Hair"`).

Аналитика (раздел «Unit-тесты» задания):

| Запрос | Пример |
| --- | --- |
| Мастера со стажем от N лет (по умолчанию 5) | `GET /analytics/experienced-masters?minExperience=5` |
| Свободные окна мастера на дату (рабочий день 09:00–18:00) | `GET /analytics/masters/1/free-slots?date=2024-06-01` |
| Топ популярных услуг | `GET /analytics/popular-services?top=5` |
| Клиенты с повторными записями за месяц | `GET /analytics/repeat-clients?year=2024&month=6` |
| Клиенты, записанные к нескольким мастерам, по дате рождения | `GET /analytics/clients-with-multiple-masters` |

Все персональные данные вымышлены.

## Тесты

```sh
dotnet test BeautySalon.slnx --configuration Release
```

Тесты запускаются в GitHub Actions при каждом push и pull request (`.github/workflows/tests.yml`). Unit-тесты работают с in-memory реализациями репозиториев и не требуют запущенной базы данных. Интеграционный тест через Aspire поднимает отдельные PostgreSQL и Kafka, отправляет повреждённое и корректное сообщения, проверяет сохранение корректной записи через API и удаляет её после проверки. Для него нужен Docker.
