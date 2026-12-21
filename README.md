# Информационная система «Ветеринарная клиника» (Лабораторная работа №4)

Распределённое многослойное приложение на платформе **.NET 10** и **.NET Aspire 13.5** с асинхронным обменом сообщениями через брокер **NATS JetStream**, реляционной базой данных **MySQL** (через **Entity Framework Core**) и генерацией синтетических данных с помощью библиотеки **Bogus**.

---

## Архитектура решения

Система построена по принципам **Clean Architecture** и включает оркестрацию микросервисов и инфраструктуры в коде:

### 1. Ядро и бизнес-логика
* **`VetClinic.Domain`** — доменные сущности (`Owner`, `Pet`, `Breed`, `Vet`, `Specialization`, `Service`, `Appointment`) и интерфейсы репозиториев.
* **`VetClinic.Domain.Shared`** — общие перечисления (`Species`, `RepeatVisitIndicator`).
* **`VetClinic.Application.Contracts`** — контракты сервисов и неизменяемые DTO (`record`).
* **`VetClinic.Application`** — реализация бизнес-логики, аналитических запросов и маппинга сущностей в DTO.

### 2. Инфраструктура и хранение данных
* **`VetClinic.EfCore`** — контекст базы данных `VetClinicDbContext` (провайдер **Pomelo MySQL**), конфигурация связей (`Fluent API`), конвенция именования **`snake_case`** (`EFCore.NamingConventions`), миграции и начальное наполнение БД (`HasData`).
* **`VetClinic.Nats`** — инфраструктура потребителя сообщений NATS JetStream (`VetClinicNatsConsumer`), вычитывающая пачки сгенерированных контрактов из стрима и сохраняющая их в MySQL.

### 3. Генерация синтетических данных
* **`VetClinic.Generator`** — библиотека генерации реалистичных приёмных листов (`AppointmentCreateUpdateDto`) с использованием библиотеки **Bogus** (локаль `ru`, случайные диагнозы, номера кабинетов, даты визитов и привязка к существующим сущностям).
* **`VetClinic.Generator.Host`** — фоновый сервис-воркер (`GeneratorCommandWorker` + `VetClinicNatsProducer`), который принимает команды из NATS, генерирует пачки данных заданного размера (`BatchSize`, `WaitTime`) и публикует их в стрим **NATS JetStream**.

### 4. Презентация, оркестрация и тестирование
* **`VetClinic.Api.Host`** — REST API с интерактивной документацией **Scalar UI**, эндпоинтом запуска генерации (`POST /api/Generator/appointments`), фоновым подписчиком NATS и автоматическим применением миграций при запуске.
* **`VetClinic.AppHost`** — оркестратор **.NET Aspire**, поднимающий контейнеры **MySQL** (с постоянным томом данных) и **NATS** (с включённым **JetStream**), а также связывающий `vetclinic-api` и `vetclinic-generator`.
* **`VetClinic.ServiceDefaults`** — общие настройки OpenTelemetry (трассировка, метрики, логи) и проверок работоспособности (`/health`, `/alive`).
* **`VetClinic.Tests` / `VetClinic.IntegrationTests`** — модульные тесты бизнес-логики и интеграционные тесты с поднятием реальной инфраструктуры через `Aspire.Hosting.Testing`.

---

## Схема взаимодействия через NATS JetStream

1. **Инициация запроса:** Пользователь через **Scalar UI** основного сервера (`vetclinic-api`) вызывает `POST /api/Generator/appointments?count=5`.
2. **Отправка команды:** `GeneratorController` публикует команду с требуемым количеством записей в тему NATS (`vetclinic.appointments.generate`).
3. **Генерация и публикация в стрим:** `GeneratorCommandWorker` в `VetClinic.Generator.Host` получает команду, разбивает генерацию на пачки (`BatchSize`) через **Bogus** и отправляет сериализованные контракты в стрим **NATS JetStream** (`VETCLINIC_STREAM`).
4. **Потребление и сохранение в БД:** Durable Pull Consumer (`VetClinicNatsConsumer`) в `VetClinic.Api.Host` вытягивает сообщения из стрима, сохраняет приёмные листы в **MySQL** через `IAppointmentAppService` и подтверждает обработку (`AckAsync`).

---

## Требования для запуска

* **.NET 10 SDK**
* **Docker Desktop** (запущенный демон Docker для контейнеров MySQL и NATS)

---

## Инструкция по запуску

1. Убедитесь, что **Docker Desktop** запущен.
2. Запустите оркестратор **`VetClinic.AppHost`**:
   ```bash
   dotnet run --project VetClinic.AppHost
   ```
3. В открывшемся **Aspire Dashboard** перейдите по ссылке ресурса **`vetclinic-api`** и добавьте к адресу `/scalar` (либо откройте прямую ссылку на **Scalar UI**).
4. Для проверки генерации через брокер сообщений:
   * Выполните **`POST /api/Generator/appointments`** с нужным параметром `count` (сервер вернёт `202 Accepted`).
   * Выполните **`GET /api/Appointment`**, чтобы убедиться, что сгенерированные приёмные листы сохранились в базу данных MySQL.
5. Вкладка **Traces** в Aspire Dashboard позволяет отследить сквозную распределённую трассировку запроса от API через NATS до сохранения в MySQL.

---

## Запуск тестов

* **Модульные тесты:**
  ```bash
  dotnet test VetClinic.Tests
  ```
* **Интеграционные тесты (с поднятием Docker-контейнеров через Aspire):**
  ```bash
  dotnet test VetClinic.IntegrationTests
  ```
