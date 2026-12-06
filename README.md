# Разработка корпоративных приложений лабораторная №3

## Вариант

| | |
|---|---|
| Номер варианта | 21 |
| Предметная область | Музей |
| База данных по варианту | MySQL |
| Шина сообщений по варианту | Kafka |

### Предметная область

В системе музея хранится информация о выставках, экскурсиях, посетителях и приобретённых билетах.

- **Выставка**: название, тематика, номер зала, дата начала и дата окончания. Тематика выставки — перечисление `ExhibitionTheme`.
- **Экскурсия**: дата, время начала, продолжительность, список посещаемых выставок.
- **Посетитель**: ФИО, телефон, дата рождения.
- **Билет (контракт)**: экскурсия, посетитель, тип билета (взрослый или льготный, перечисление `TicketType`), цена.

### Аналитические запросы

1. Топ-5 выставок по количеству посетителей.
2. Список экскурсий с минимальным количеством участников.
3. Сводная информация о посещаемости по каждой тематике выставок за указанный период: общее число посетителей, общая стоимость билетов, среднее, минимальное и максимальное число посетителей в день.
4. Сведения обо всех экскурсиях в выбранном зале за заданный период.
5. Сведения обо всех посетителях, купивших билеты на выбранную экскурсию, упорядоченные по ФИО.

## Что реализовано в лабораторной работе 3

- Новый проект `Museum.Infrastructure.MySql`: репозитории, реализующие те же интерфейсы, что и в `Infrastructure.InMemory`, но поверх базы данных MySQL (Entity Framework Core). Сервисы и контроллеры не менялись, заменена только регистрация в `Program.cs`: `AddMySqlPersistence(...)` вместо `AddInMemoryPersistence()`.
- `MuseumDbContext` и настройки таблиц (`IEntityTypeConfiguration`): ограничения длины полей, внешние ключи, связь «многие ко многим» между экскурсиями и выставками, хранение перечислений в виде строк.
- Миграция `InitialCreate` создаёт таблицы `Exhibitions`, `Visitors`, `Tours`, `TourExhibitions`, `Tickets` и заполняет их начальными данными из `DataSeeder`.
- Миграции применяются автоматически при старте сервера.
- Оркестратор .NET Aspire (`Museum.AppHost`) запускает MySQL в контейнере, создаёт базу `museum`, передаёт серверу строку подключения и запускает сервер после готовности базы.
- Выставку, посетителя или экскурсию, на которые есть ссылки, удалить нельзя (проверяется в сервисах, а в базе заданы ограничения внешних ключей).

## Технологический стек

- Платформа: .NET 10.0
- Веб-фреймворк: ASP.NET Core Web API
- ORM: Entity Framework Core 10, провайдер `Microting.EntityFrameworkCore.MySql` (форк Pomelo для EF Core 10), миграции
- База данных: MySQL (контейнер Docker, запускается через Aspire)
- Оркестрация: .NET Aspire (`Museum.AppHost`)
- Документация API: OpenAPI + Scalar (`/scalar`)
- Логирование: `ILogger` в контроллерах
- Фреймворк тестирования: xUnit v3
- Continuous Integration: GitHub Actions
- Архитектура: слоистая, Repository pattern, Dependency Injection

## Запуск

Требуется .NET 10 SDK и запущенный Docker.

```bash
dotnet run --project Museum.AppHost
```

Панель Aspire откроется в браузере, там же будет ссылка на Scalar сервера.

## Структура решения

```text
Museum.slnx
├── Museum.Shared/                     — общие типы (ExhibitionTheme, TicketType)
├── Museum.Domain/                     — доменная модель, DataSeeder, интерфейсы репозиториев
├── Museum.Contracts/                  — DTO и интерфейсы сервисов
├── Museum.Application/                — бизнес-логика, маппинг
├── Museum.Infrastructure.InMemory/    — репозитории поверх коллекций в памяти
├── Museum.Infrastructure.MySql/       — репозитории поверх MySQL (EF Core)
│   ├── MuseumDbContext.cs
│   ├── MuseumDbContextFactory.cs
│   ├── Configurations/                — настройки таблиц и начальные данные
│   ├── Repositories/
│   ├── Migrations/                    — миграции
│   └── DependencyInjection/
├── Museum.Api/                        — REST API
├── Museum.AppHost/                    — оркестратор .NET Aspire: MySQL и сервер
└── Museum.Tests/                      — модульные тесты (xUnit v3)
```

## Лабораторная работа 4  Инфраструктура


`Museum.Generator` создаёт контракты билетов с помощью Bogus и отправляет их в топик `museum-tickets`. `Museum.Api` читает сообщения из Kafka, сохраняет посетителя и билет в MySQL и подтверждает обработку после сохранения. Для просмотра сообщений используется Kafbat

### Запуск

Нужны .NET 10 SDK и запущенный Docker Desktop

```bash
dotnet run --project Museum.AppHost/Museum.AppHost.csproj
```

В логах `museum-generator` видно отправку билетов в Kafka, а в логах `museum-api` — сохранение в MySQL. Ссылка на Kafbat находится в строке `kafka-ui`

### Тесты

```bash
dotnet test Museum.slnx
```

Тесты на xUnit v3 запускаются локально и в GitHub Actions

<img width="1280" height="660" alt="IMAGE 2026-12-07 03:46:20" src="https://github.com/user-attachments/assets/8a8bb6e9-ce3c-49b1-8d47-d738aa65776b" />
<img width="1280" height="660" alt="IMAGE 2026-12-07 03:46:17" src="https://github.com/user-attachments/assets/47e19bf5-e0c6-48ff-a986-0d708c541f68" />

