# FitnessGym

Учебный проект по дисциплине «Разработка корпоративных приложений».

## О проекте

Приложение для управления фитнес-клубом: учёт клиентов, тренеров и записей на персональные занятия. Данные хранятся в MySQL, серверное приложение и база данных запускаются через оркестратор .NET Aspire.

**Вариант:** 7

- **Предметная область:** Фитнес-клуб
  - Клиент характеризуется паспортными данными, ФИО, полом, датой рождения, телефоном и сроком действия абонемента.
  - Тренер имеет специализацию и стаж работы.
  - Запись на занятие содержит дату и время, зал и признак пробного посещения.
- **База данных:** MySQL
- **Шина данных:** gRPC

## Технологии

- **Платформа:** .NET 10
- **Веб-фреймворк:** ASP.NET Core Web API
- **Доступ к данным:** EF Core 10, MySQL (миграции + начальное заполнение)
- **Оркестрация:** .NET Aspire 13.6 (API и MySQL в Docker)
- **Документация API:** OpenAPI + Scalar
- **Тестирование:** xUnit v3
- **Авторизация:** JWT, учётные записи хранятся в БД

## Структура проекта

```text
FitnessGym/
├── FitnessGym.Domain/                  # Объектная модель данных и интерфейсы репозиториев
│   ├── Entities/                       # Сущности (Person, Client, Trainer, TrainingSession, Specialization, User)
│   ├── Enums/                          # Перечисления (Gender, Hall)
│   ├── Interfaces/                     # Интерфейсы репозиториев (IRepository<T> и его наследники)
│   └── Data/                           # DataSeeder (тестовые данные)
├── FitnessGym.Contracts/               # DTO и интерфейсы сервисов
├── FitnessGym.Application/             # Бизнес-логика (CRUD-сервисы, аналитика, аутентификация)
├── FitnessGym.Infrastructure.EFCore/   # DbContext, конфигурации сущностей, миграции, репозитории
├── FitnessGym.Infrastructure.InMemory/ # Реализация репозиториев в памяти
├── FitnessGym.Api/                     # Контроллеры, OpenAPI, обработка исключений, JWT
├── FitnessGym.AppHost/                 # Оркестратор Aspire (API + MySQL)
├── FitnessGym.ServiceDefaults/         # Общие настройки сервисов Aspire
└── FitnessGym.Tests/                   # Unit-тесты (используют общий DataSeeder)
```

## Запуск

Требуются .NET 10 SDK и Docker.

```bash
dotnet restore
dotnet run --project FitnessGym.AppHost
```

Aspire поднимает контейнер MySQL с томом `fitnessgym-mysql-data`, применяет миграции при старте API и открывает панель управления, где доступны ссылки на API и документацию Scalar (`/scalar/v1`).

## Миграции

```bash
dotnet ef migrations add <Название> --project FitnessGym.Infrastructure.EFCore
```

Миграции применяются автоматически при запуске серверного приложения.

## Тестирование и авторизация

- Unit-тесты: `dotnet test`
- JWT-токен выдаёт `POST /api/auth/login`; учётная запись администратора создаётся миграцией:
  - Логин: `admin`
  - Пароль: `password`
- Полученный токен вставляется в окно авторизации Scalar.
