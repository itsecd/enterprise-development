# FitnessClub — «Фитнес-клуб»

Лабораторные работы по курсу [«Разработка корпоративных приложений»](https://github.com/itsecd/enterprise-development).

**Вариант 35** — предметная область «Фитнес-клуб», СУБД MS SQL Server, брокер сообщений Kafka.

## Предметная область

В базе данных фитнес-клуба содержится информация о записях клиентов на персональные занятия к тренерам.

- **Person** — базовый класс с персональными данными, общими для клиента и тренера: номер паспорта, имя, фамилия, пол (`Gender` — перечисление), дата рождения. Полное имя (`FullName`) вычисляется как «Фамилия Имя».
- **Client** — клиент фитнес-клуба: телефон, дата начала и дата окончания абонемента.
- **Trainer** — тренер: специализация (сущность-справочник `Specialization`), стаж работы.
- **Specialization** — справочник специализаций тренеров.
- **Booking** — запись клиента на занятие: клиент, тренер, дата и время занятия, название зала, признак пробного посещения.

Идентификаторы сущностей — `Guid`. Свойства объявлены через `init` (неизменяемы после конструирования), обязательные поля помечены `required`. `Booking` ссылается на клиента и тренера по их идентификаторам.

## Структура решения

- `src/FitnessClub.Domain` — сущности предметной области, перечисления, интерфейсы репозиториев (паттерн Repository), генератор тестовых данных.
- `src/FitnessClub.Contracts` — DTO с валидационными атрибутами и интерфейсы сервисов.
- `src/FitnessClub.Application` — реализация сервисов: маппинг сущностей в DTO, бизнес-логика, аналитические запросы.
- `src/FitnessClub.Infrastructure.InMemory` — реализации репозиториев поверх коллекций в памяти.
- `src/FitnessClub.ServiceDefaults` — настройки OpenTelemetry, health checks, service discovery и HTTP resilience.
- `src/FitnessClub.Api` — REST API сервер (ASP.NET Core, .NET 10).
- `tests/FitnessClub.Tests` — unit-тесты аналитических запросов (xUnit v3).

Хранение данных абстрагировано за интерфейсами репозиториев: переход с коллекций
в памяти на СУБД выполняется заменой реализаций в конфигурации DI.
Контроллеры, сервисы и репозитории используют асинхронные контракты.
Проверка существования связанных сущностей выполняется в Application; удаление
клиентов, тренеров и специализаций, на которые ссылаются другие записи,
возвращает конфликт HTTP 409.
За клиентов, тренеров, специализации и занятия отвечают отдельные сервисы,
аналитические запросы реализованы в `AnalyticsService`.

## Лабораторная работа №1 «Классы»

Объектная модель предметной области и unit-тесты аналитических запросов:
данные хранятся в памяти, не менее 10 экземпляров каждого класса.

1. Тренеры, стаж работы которых не менее 5 лет.
2. Проверка доступности зала для записи в данный момент.
3. Клиенты с просроченным абонементом, упорядоченные по ФИО.
4. Занятия за текущий месяц в выбранном зале.
5. Топ-5 наиболее популярных тренеров.

## Лабораторная работа №2 «Сервер»

REST API сервер, реализующий базовые CRUD-операции над сущностями
и предоставляющий результаты аналитических запросов. Данные хранятся в памяти
в виде коллекций.

### Запуск

```bash
dotnet run --project src/FitnessClub.Api
```
Сервер доступен на https://localhost:<port>. Swagger (OpenAPI) доступен по пути /swagger.
Проверки состояния ServiceDefaults доступны по `/health` и `/alive` в Development.

Ожидаемые ошибки возвращаются в формате ProblemDetails: 400 — некорректный запрос,
404 — отсутствующая сущность, 409 — конфликт связей, 500 — непредвиденная ошибка.

CRUD-эндпоинты
  Сущность	                           Методы
Клиенты	           GET/POST /api/clients, GET/PUT/DELETE /api/clients/{id}
Тренеры	           GET/POST /api/trainers, GET/PUT/DELETE /api/trainers/{id}
Специализации	     GET/POST /api/specializations, GET/PUT/DELETE /api/specializations/{id}
Занятия	           GET/POST /api/bookings, GET/PUT/DELETE /api/bookings/{id}


Аналитические эндпоинты
          Запрос	                                       Эндпоинт
Тренеры со стажем не менее 5 лет	  GET /api/analytics/trainers/experienced?minYears=5
Доступность зала для записи	        GET /api/analytics/halls/{hallName}/availability?at=...
Клиенты с просроченным абонементом	GET /api/analytics/clients/expired
Занятия за текущий месяц в зале	    GET /api/analytics/halls/{hallName}/bookings?year=...&month=...
Топ-5 популярных тренеров	          GET /api/analytics/trainers/top?count=5


Запуск тестов
```bash
dotnet test
```

## Лабораторная работа №3 «ORM»

В третьей лабораторной работе InMemory-хранилище заменено на Microsoft SQL Server
с использованием Entity Framework Core 10.

### Реализованные изменения

- Добавлен проект `FitnessClub.Infrastructure.SqlServer` с контекстом `FitnessClubDbContext`.
- Реализованы SQL Server-репозитории для клиентов, тренеров, специализаций и записей на занятия.
  Контракты репозиториев и сервисный слой сохранены, поэтому контроллеры и бизнес-логика
  не зависят от конкретной СУБД.
- Настроено отображение модели `Person` по стратегии TPC: первичный ключ объявлен
  на корневом типе `Person`, данные клиентов и тренеров хранятся в отдельных таблицах
  `Clients` и `Trainers`.
- Подключение `FitnessClubDbContext` регистрируется через Aspire-интеграцию
  `AddSqlServerDbContext`; строка подключения берётся из ресурса Aspire или
  `ConnectionStrings:fitnessclub` в `appsettings.json`, без резервного хардкода в коде.
- Начальные данные загружаются отдельным `ClubDataSeeder` после применения миграций.
  Идентификаторы генерируются детерминированно и не содержат `Guid.Empty`; миграция
  отвечает только за создание схемы БД.
- Настроены внешние ключи от тренеров к специализациям и от записей к клиентам/тренерам,
  ограничения уникальности паспортных номеров и названий специализаций, индексы для аналитических запросов.
- Добавлена миграция `20261120010000_InitialCreate`.
- При запуске API выполняется `Database.MigrateAsync()`. Если таблица специализаций пуста,
  база заполняется исходным набором из `ClubDataSeeder` (12 клиентов, 12 тренеров,
  10 специализаций и 26 записей).
- В `FitnessClub.AppHost` добавлен ресурс SQL Server и база `fitnessclub`.
  Aspire запускает SQL Server и API, передавая приложению строку подключения.
В API подключение к EF Core настраивается через `AddSqlServerDbContext<FitnessClubDbContext>("fitnessclub")`.

### Структура хранения

| Таблица | Назначение |
|---|---|
| `Clients` | Клиенты и сведения об абонементах |
| `Trainers` | Тренеры, стаж и ссылка на специализацию |
| `Specializations` | Справочник специализаций |
| `Bookings` | Записи клиентов на занятия |

### Запуск через .NET Aspire

Требуются .NET SDK 10 и Docker Desktop (или совместимый Docker Engine).

Из корня решения:

```bash
dotnet run --project src/FitnessClub.AppHost
```

Откройте адрес панели Aspire, который появится в терминале. В панели будут доступны
ресурсы SQL Server и `fitnessclub-api`. При первом запуске Aspire создаст контейнер SQL Server,
а API применит миграцию и заполнит базу начальными данными.

Swagger доступен по адресу API, путь `/swagger`.

### Запуск API отдельно

Для запуска без Aspire укажите строку подключения в `src/FitnessClub.Api/appsettings.json`
или через переменную окружения `ConnectionStrings__fitnessclub`. Например:

```text
Server=localhost,1433;Database=FitnessClub;User Id=sa;Password=<YOUR_PASSWORD>;TrustServerCertificate=True;Encrypt=False
```

SQL Server должен быть предварительно запущен и доступен по указанному адресу.

### Работа с миграциями

В проект добавлен локальный манифест инструмента `dotnet-ef`. Восстановите инструмент:

```bash
dotnet tool restore
```

Применить существующие миграции:

```bash
dotnet ef database update --project src/FitnessClub.Infrastructure.SqlServer --startup-project src/FitnessClub.Api
```

Создать следующую миграцию после изменения модели:

```bash
dotnet ef migrations add <MigrationName> --project src/FitnessClub.Infrastructure.SqlServer --startup-project src/FitnessClub.Api
```

Миграции также применяются автоматически при старте API.

### Unit-тесты

Тестовый проект и InMemory-реализации сохранены для изолированных unit-тестов
бизнес-логики. Для запуска:

```bash
dotnet test
```

В API зарегистрирована SQL Server-инфраструктура; InMemory-проект больше не используется
сервером в качестве основного хранилища.


## Лабораторная работа №4 — инфраструктура (вариант 35)

**Предметная область:** фитнес-клуб. **СУБД:** Microsoft SQL Server. **Технология обмена:** Kafka — сервис генерации сам публикует контракты в Kafka-топик, а API через фоновый consumer читает их и сохраняет в БД.

### Реализованные компоненты

- `FitnessClub.Generator` — отдельное приложение (`BackgroundService` на `Microsoft.Extensions.Hosting`) на Bogus. По варианту 35 генератор сам является Kafka-продюсером: формирует пакеты контрактов записей на занятия и публикует их напрямую в топик `fitnessclub-bookings` с подтверждением брокера (`Acks.All`), идемпотентностью продюсера и экспоненциальными повторами при сбоях публикации. Проект ссылается только на `FitnessClub.Contracts` и не зависит от API, Application или Infrastructure. Параметры (топик, размер и число пакетов, интервал, сид) берутся из конфигурации через `IOptions<GeneratorOptions>` с валидацией.
- `BookingGenerator` (Bogus) — формирует контракты `BookingImportDto`, ссылающиеся на существующих сид-клиентов и сид-тренеров через общий источник `FitnessClub.Domain.Seeds.SeedIds`. Для выбора идентификатора используется `PickRandom(SeedIds.Clients.ToArray())` — явный массив `Guid[]` выбирает нужную перегрузку Bogus (для `IReadOnlyList<Guid>` сработала бы `params`-перегрузка и вернула бы весь список).
- `KafkaBookingPublisher` — продюсер Kafka внутри генератора: сериализует `BookingImportDto` и публикует в топик с ключом `Booking.Id`, до 8 повторов с экспоненциальной задержкой при `KafkaException`.
- `KafkaBookingConsumer` — фоновый consumer API читает сообщения из `fitnessclub-bookings`, проверяет существование связанных клиента и тренера и сохраняет записи в SQL Server. Обработка идемпотентна по `Booking.Id`; offset подтверждается только после успешной транзакции БД. Сообщение, не сохранённое после 5 попыток (например, при отсутствии ссылочных клиента/тренера), пропускается — offset коммитится с ошибкой в журнале, чтобы одна плохая запись не блокировала партицию.
- `FitnessClub.AppHost` — запускает SQL Server, Kafka, API и генератор в рамках .NET Aspire. Генератор ссылается на Kafka (не на API) и ждёт готовности брокера.

### Запуск

Требуются .NET SDK 10 и Docker. Из корня репозитория выполните:

```bash
dotnet restore FitnessClub.sln
dotnet run --project src/FitnessClub.AppHost/FitnessClub.AppHost.csproj
```

Aspire поднимет SQL Server и Kafka, затем API и генератор. При старте генератор публикует один пакет из 25 записей в топик `fitnessclub-bookings`; consumer API читает их и сохраняет в БД. Параметры генерации настраиваются в `src/FitnessClub.Generator/appsettings.json` (секция `Generator`: `Topic`, `BatchSize`, `BatchCount`, `IntervalSeconds`, `Seed`); размер пакета можно также задать аргументом командной строки:

```bash
dotnet run --project src/FitnessClub.Generator -- 100
```

Bootstrap-сервер Kafka и для генератора, и для API берётся только из `ConnectionStrings:kafka` (Aspire service discovery); при отсутствии — приложение падает с понятной ошибкой, без захардкоженных адресов. Имя топика для API задаётся через `Kafka:Topic` (`Kafka__Topic`).

> Примечание: решение собрано и проверено (`dotnet build` — без ошибок, `dotnet test` — 9/9 тестов проходят) на .NET SDK 10. Интеграционный запуск через Aspire (SQL Server и Kafka в Docker) требует установленного Docker и проверяется на машине разработчика.
