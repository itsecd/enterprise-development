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
│   ├── FitnessClub.EntityEvents.Consumer   # Обработка заявок через API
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

1. Генератор параллельно запрашивает клиентов, тренеров и залы через API. Он хранит их идентификаторы и обновляет списки раз в минуту.
2. Каждые 5 секунд генератор отправляет JSON с полями `BookingEditDto` в `fitnessclub.bookings.v1`. Ключ сообщения содержит уникальный идентификатор операции. При временной ошибке отправки сохраняются и ключ, и тело заявки.
3. Consumer проверяет формат заявки и вызывает `POST /api/bookings`. Существующий `BookingService` проверяет расписание. Идентификатор брони назначается при сохранении в MySQL. Публикация CRUD-событий через старый интерфейс API отключена в регистрации Kafka.
4. При сетевых сбоях, тайм-ауте, HTTP 408, 429 или 5xx Polly повторяет обработку до трёх раз с интервалом 2 секунды. После исчерпания попыток заявка попадает в `fitnessclub.bookings.dlt.v1`. Ошибки формата, валидации и конфликты с другой тренировкой попадают туда сразу. В DLT сохраняются исходное сообщение, его адрес в Kafka, ошибка и число повторов.
5. Consumer подтверждает offset вручную после успешной обработки или подтверждённой отправки в DLT. При временной ошибке записи в DLT или подтверждения offset чтение возобновляется с последней подтверждённой позиции группы.

**Повторная доставка.** Consumer хранит до 4096 обработанных ключей в памяти. Повтор с тем же ключом и данными пропускается, повтор с другими данными попадает в DLT. Если API вернул 409, consumer ищет точное совпадение всех полей в расписании зала. Это покрывает потерю ответа API и повтор после перезапуска, пока бронь сохранилась без изменений. Ключ в MySQL не записывается. Гарантии exactly-once нет, в DLT также возможны повторы.

**Настройки.** Имена топиков, группу, повторы и флаг `Generator:Enabled` задаёт `aspire/FitnessClub.AppHost/appsettings.json`. Интервал `Generator:IntervalSeconds` находится в `src/FitnessClub.DataGenerator/appsettings.json`. Адреса API и Kafka передаёт Aspire.

При повторном использовании тома Kafka consumer пропускает старые события с заголовком `event-type`. Прежний топик `fitnessclub.bookings.retry.v1` больше не создаётся и не читается. Данные в нём остаются на диске.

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
