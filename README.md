# FitnessClub — лабораторная работа 4

Генератор отправляет заявки на бронирование в Apache Kafka. Отдельный consumer передаёт их в REST API фитнес-клуба. API проверяет расписание и сохраняет бронирования в MySQL.

## Технологии

- .NET 10 и ASP.NET Core;
- Entity Framework Core с Pomelo.EntityFrameworkCore.MySql;
- MySQL 9.7;
- Apache Kafka;
- .NET Aspire 13.6;
- xUnit v3;
- Scalar и OpenAPI.

## Архитектура

```text
FitnessClub
├── aspire
│   └── FitnessClub.AppHost                 # Запуск сервисов, MySQL, Kafka и Kafka UI
├── src
│   ├── FitnessClub.Api                     # REST API и OpenAPI
│   ├── FitnessClub.Application             # Сервисы, валидация и маппинг
│   ├── FitnessClub.Contracts               # DTO и контракты сервисов
│   ├── FitnessClub.DataGenerator           # Генерация заявок с помощью Bogus
│   ├── FitnessClub.Domain                  # Сущности и начальные данные
│   ├── FitnessClub.Bookings.Consumer       # Обработка заявок через API
│   ├── FitnessClub.Infrastructure.EfCore   # DbContext, репозитории и миграции
│   ├── FitnessClub.Infrastructure.Kafka    # Настройки, публикация заявок и ошибок
│   ├── FitnessClub.KafkaInitializationService # Создание и проверка топиков
│   ├── FitnessClub.MigrationService        # Одноразовое применение миграций
│   └── FitnessClub.Shared                  # Общие типы
└── tests
    ├── FitnessClub.Application.Tests       # Модульные тесты
    └── FitnessClub.Integration.Tests       # Интеграционные тесты API, Kafka и MySQL
```

### Модель базы данных

Для иерархии `Person → Client/Trainer` используется стратегия TPH: клиенты и тренеры хранятся в общей таблице `people` с дискриминатором. Залы, специализации и бронирования находятся в таблицах `halls`, `specializations` и `bookings`.

Начальные данные берутся из `FitnessClub.Domain/Seeds/SeedData.cs` и добавляются через `UseAsyncSeeding` при создании базы данных. EF Core самостоятельно сохраняет связанный граф сущностей и устанавливает внешние ключи.

## Требования

Перед запуском необходимо установить:

- [.NET 10 SDK](https://dotnet.microsoft.com/download);
- [Docker Desktop](https://www.docker.com/products/docker-desktop/);
- [Aspire CLI](https://aspire.dev/reference/cli/install-script/).

## Запуск

1. Запустить Docker Desktop.
2. Открыть терминал в каталоге `FitnessClub`.
3. Выполнить:

```powershell
aspire run
```

Aspire запускает две цепочки параллельно.

```text
MySQL → MigrationService → API ───────────┐
                                         ├→ DataGenerator и Consumer
Kafka → KafkaInitializationService ───────┘
```

`MigrationService` применяет миграции, выполняет начальное заполнение созданной базы и завершает работу. API запускается только после успешного завершения миграций.

Aspire проверяет доступность брокера по метаданным. Автосоздание топиков отключено. `KafkaInitializationService` создаёт недостающие топики, повторяет запрос при временных ошибках и ждёт лидеров всех партиций. Генератор и consumer запускаются после завершения инициализации и готовности API.

В терминале появится ссылка на Aspire Dashboard. Откройте Kafka UI из списка ресурсов, чтобы посмотреть сообщения и смещения группы. Сохранённые бронирования доступны через `GET /api/bookings`.

## Документация API

После запуска перейти по адресу API:

- Scalar: `/scalar/v1`;
- OpenAPI JSON: `/openapi/v1.json`;
- Health check: `/health`.

Точный порт API указан в Aspire Dashboard.

API поддерживает CRUD-операции для клиентов, тренеров, специализаций, залов и бронирований, а также аналитические запросы:

- тренеры с заданным минимальным стажем;
- клиенты с просроченными абонементами;
- самые популярные тренеры;
- доступность зала в указанное время;
- бронирования зала за указанный месяц.

## Бронирования через Kafka

1. Каждые 5 секунд генератор выбирает клиента, тренера и зал. Он параллельно получает справочники из API и кеширует только идентификаторы на одну минуту. При недоступности API или пустом списке пропускает текущую итерацию.
2. Генератор передаёт `BookingEditDto` в `IBookingPublisher`. Реализация для Kafka записывает JSON в `fitnessclub.bookings.v1`. Ключом служит GUID операции. Если отправка временно невозможна, генератор ждёт и повторяет отправку той же заявки с тем же ключом.
3. Consumer читает JSON и вызывает `POST /api/bookings`. API проверяет данные и расписание, затем сохраняет бронь в MySQL. API работает независимо от Kafka.
4. За повторы при сетевых ошибках, тайм-аутах, HTTP 408, 429 и 5xx отвечает стандартный HTTP-обработчик из `ServiceDefaults`. Если запрос окончательно завершился ошибкой, consumer отправляет заявку в `fitnessclub.bookings.dlt.v1`. Некорректный JSON, ошибки валидации и конфликт с другой тренировкой попадают туда без повторов. В DLT сохраняются исходная запись, её позиция, причина и время ошибки.
5. После успешной обработки или доставки в DLT consumer вызывает `StoreOffset`. Kafka-клиент периодически подтверждает накопленные позиции в фоне. Пока DLT временно недоступен, consumer ждёт доставки текущего сообщения.

## Работа с миграциями

Миграции находятся в `src/FitnessClub.Infrastructure.EfCore/Migrations` и применяются автоматически при запуске через Aspire.

`FitnessClubDbContextFactory` позволяет EF Core Tools создавать контекст во время проектирования без запуска Aspire и подключения к MySQL. Во время обычного запуска приложения эта фабрика не используется.

## Сборка и тестирование

Из каталога `FitnessClub`:

```powershell
dotnet build FitnessClub.slnx
dotnet test --solution FitnessClub.slnx
```

Для интеграционных тестов нужен Docker Desktop. Тесты сами запускают Aspire с временными MySQL и Kafka. Генератор выключен. `KafkaBookingTests` отправляет заявки в Kafka, проверяет сохранённые данные через API и читает ошибки из DLT. Отдельный запуск `aspire run` не требуется.
