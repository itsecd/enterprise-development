# MuseumSystem

Корпоративное приложение для управления музеем на платформе .NET 10.

## Задание

**Вариант 20:**
*   **Доменная область:** Музей
*   **База данных:** PostgreSQL (Лаб. 3)
*   **Брокер сообщений:** RabbitMQ (Лаб. 4)

### Предметная область

В системе хранятся сведения об экскурсиях, посетителях и билетах.
*   **Экскурсия** характеризуется датой, временем начала, продолжительностью, посещаемыми выставками.
*   **Выставка** содержит сведения о названии, тематике, номере зала, дате начала и дате окончания.
*   **Посетитель** характеризуется ФИО, телефоном, датой рождения.
*   **Билет** содержит информацию об экскурсии и посетителе, тип билета и цену.

---

## Что реализовано в Лабораторной №4 (Инфраструктура)

1. **Сервис генерации данных:** Добавлен проект `MuseumSystem.Generator` - отдельное ASP.NET Core приложение, которое генерирует контракты билетов при помощи Bogus. Проект ссылается только на `MuseumSystem.Contracts` и `MuseumSystem.ServiceDefaults`, референсов на серверные проекты (`Domain`, `Services`, `Infrastructure.*`, `Api`) нет.
2. **Передача контрактов через RabbitMQ:** Согласно варианту задания шиной сообщений выбран RabbitMQ. Генератор публикует пачку контрактов в topic-exchange `museum-tickets` с routing key `ticket.created`, сообщения помечаются как persistent. Сервер читает очередь `museum-tickets` и сохраняет контракты в базу данных.
3. **Ретраи при подключении к брокеру:** Реализованы с двух сторон. Генератор использует `RabbitMqConnectionProvider`, который повторяет попытку подключения заданное число раз (`RabbitMQ:RetryAttempts`) с паузой (`RabbitMQ:RetryDelaySeconds`) и переиспользует одно соединение между запросами. Консьюмер на сервере при недоступности очереди переподключается каждые 5 секунд, не роняя приложение.
4. **Обработка невалидных контрактов:** Контракты, пришедшие из шины, не проходят через `[ApiController]`, поэтому `TicketService.ReceiveBatchAsync` валидирует их вручную через `Validator.TryValidateObject`. Невалидный контракт или ссылка на несуществующую экскурсию либо посетителя не прерывают обработку пачки: такой билет попадает в список отсеянных с указанием причины, остальные сохраняются.
5. **Оркестрация в Aspire:** В `AppHost` добавлены `AddRabbitMQ("rabbitmq").WithManagementPlugin()` и проект генератора. API и генератор получают строку подключения через `WithReference(rabbitmq)` и ждут готовности брокера через `WaitFor`.
6. **Ручной запуск генерации:** `GET /api/generator?batchSize=&payloadLimit=&waitTime=` генерирует и отправляет заданное число контрактов. Автоматическая генерация при старте отключена (`Generator:RunOnStartup = false`), чтобы не засорять базу данных и не мешать интеграционным тестам.
7. **Тесты:** Добавлены unit-тесты приема пачки: успешное сохранение, частичный отсев невалидных контрактов, пустая пачка.

---

## Структура решения

*   **MuseumSystem.Shared** - общие перечисления (Enums), используемые в Domain и Contracts.
*   **MuseumSystem.Domain** - сущности, датасидер, интерфейсы репозиториев (`IRepository<TEntity>`).
*   **MuseumSystem.Contracts** - DTO-модели для запросов/ответов и интерфейсы сервисов.
*   **MuseumSystem.Services** - бизнес-логика, мапперы.
*   **MuseumSystem.Infrastructure.InMemory** - реализация обобщенного репозитория для хранения данных в памяти.
*   **MuseumSystem.Infrastructure.EfCore** - реализация репозитория на базе Entity Framework Core.
*   **MuseumSystem.Infrastructure.RabbitMq** - консьюмер RabbitMQ: прием пачек контрактов, подтверждение обработки, переподключение при недоступности брокера.
*   **MuseumSystem.Api** - ASP.NET Core Web API (контроллеры, DI, Scalar UI, JWT, `MuseumDbContext`).
*   **MuseumSystem.Generator** - сервис генерации контрактов билетов (Bogus) и их отправки в RabbitMQ.
*   **MuseumSystem.AppHost** - оркестратор .NET Aspire.
*   **MuseumSystem.ServiceDefaults** - общие настройки телеметрии и health-check для Aspire.
*   **MuseumSystem.Tests** - unit-тесты (xUnit v3).
*   **MuseumSystem.IntegrationTests** - интеграционные тесты с Aspire (xUnit v3).

---

## Запуск проекта

Для запуска требуется **Docker Desktop**: Aspire поднимает в контейнерах PostgreSQL и RabbitMQ.

**1. Запуск всей системы через оркестратор:**
```bash
dotnet run --project MuseumSystem.AppHost
```

После запуска откройте дашборд Aspire (ссылка в консоли).
В дашборде четыре ресурса: `postgres`, `rabbitmq`, `museum-api`, `museum-generator`.

**2. Запуск Unit-тестов:**
```bash
dotnet test MuseumSystem.Tests
```

**3. Запуск Интеграционных тестов:**
```bash
cd MuseumSystem.IntegrationTests
dotnet run
```

**Проверка потока контрактов:**
1. Перейдите по ссылке на `museum-api` в дашборде и авторизуйтесь (`POST /api/auth/login`, затем кнопка Authorize).
2. Выполните `GET /api/tickets` и запомните количество билетов.
3. Перейдите по ссылке на `museum-generator` и вызовите `GET /api/generator?batchSize=5&payloadLimit=20&waitTime=2`.
4. Снова выполните `GET /api/tickets`: количество билетов выросло на 20.

Веб-панель RabbitMQ доступна по ссылке `rabbitmq` в дашборде (логин и пароль `guest`). На вкладке Queues видно очередь `museum-tickets` и график публикаций.

## Документация API

Для документации используется нативный Microsoft.AspNetCore.OpenApi
и современный интерфейс Scalar.
После запуска через Aspire, перейдите по ссылке на museum-api в дашборде
(https://localhost:XXXX/scalar/v1).

## Аутентификация (Факультатив)
Реализована JWT-аутентификация.
*   **Эндпоинт для получения токена:** `POST /api/auth/login`
*\t**Тестовые данные:**
	- Логин: admin, Пароль: password
	- Логин: manager, Пароль: password2
	- Логин: visitor, Пароль: password3
*   В интерфейсе Scalar нажмите кнопку **Authorize** (замок) и вставьте полученный токен.

## Основные эндпоинты

### Выставки (`/api/exhibitions`)
*   `GET /api/exhibitions` - список всех выставок
*   `GET /api/exhibitions/{id}` - выставка по ID
*   `POST /api/exhibitions` - создать выставку
*   `PUT /api/exhibitions/{id}` - обновить выставку
*   `DELETE /api/exhibitions/{id}` - удалить выставку (идемпотентно)

### Экскурсии (`/api/excursions`)
*   `GET /api/excursions` - список всех экскурсий
*   `GET /api/excursions/{id}` - экскурсия по ID
*   `POST /api/excursions` - создать экскурсию
*   `PUT /api/excursions/{id}` - обновить экскурсию
*   `DELETE /api/excursions/{id}` - удалить экскурсию

### Посетители (`/api/visitors`)
*   `GET /api/visitors` - список всех посетителей
*   `GET /api/visitors/{id}` - посетитель по ID
*   `POST /api/visitors` - создать посетителя
*   `PUT /api/visitors/{id}` - обновить посетителя
*   `DELETE /api/visitors/{id}` - удалить посетителя

### Билеты (`/api/tickets`)
*   `GET /api/tickets` - список всех билетов
*   `GET /api/tickets/{id}` - билет по ID
*   `POST /api/tickets` - создать билет
*   `PUT /api/tickets/{id}` - обновить билет
*   `DELETE /api/tickets/{id}` - удалить билет

### Аналитика (`/api/analytics`)
*   `GET /api/analytics/top-exhibitions` - топ-5 выставок по количеству посетителей
*   `GET /api/analytics/minimal-participants` - экскурсии с минимальным числом участников
*   `GET /api/analytics/theme-summary?from={date}&to={date}` - сводка по тематикам за период
*   `GET /api/analytics/excursions-in-hall?hallNumber={number}&from={date}&to={date}` - экскурсии в зале за период
*   `GET /api/analytics/visitors-of-excursion/{excursionId}` - посетители выбранной экскурсии

### Генератор контрактов (`/api/generator`)
Отдельный сервис `museum-generator`, запускается оркестратором вместе с API.
*   `GET /api/generator?batchSize={n}&payloadLimit={n}&waitTime={n}` - сгенерировать и отправить в RabbitMQ заданное число контрактов билетов
