# Автосервис

Лабораторные работы курса [«Разработка корпоративных приложений»](https://github.com/itsecd/enterprise-development).

- Студент: Чиркова Александра, группа 6412
- Вариант: 61 — предметная область «Автосервис», база данных MS SQL Server, обмен генератора с сервером через NATS

## Задание

В автосервисе хранится информация о клиентах, их автомобилях, механиках, видах работ и заказах. Механик выполняет только работы своей специализации, в заказе может быть несколько видов работ.

Аналитические запросы:

1. Механики, специализирующиеся на выбранном виде работ.
2. Клиенты, чьи автомобили обслуживались у указанного механика, упорядоченные по ФИО.
3. Количество повторных обращений клиентов за последний месяц.
4. Суммарная стоимость работ для выбранного заказа.
5. Топ-5 наиболее частых видов работ.

## Что сделано

| Лабораторная | Что реализовано |
|---|---|
| 1 «Классы» | Классы предметной области, начальные данные, unit-тесты аналитических запросов на xUnit v3 |
| 2 «Сервер» | REST API на ASP.NET Core: CRUD для всех сущностей и аналитика, слои Domain, Contracts, Application, Infrastructure, Api, документация в Scalar |
| 3 «ORM» | Хранение в MS SQL Server через Entity Framework Core, миграция с начальными данными, запуск через .NET Aspire |
| 4 «Инфраструктура» | Генератор заказов на Bogus, передача заказов в API через NATS JetStream, повторные попытки при недоступности брокера |

## Архитектура

```mermaid
flowchart LR
    AppHost[AppHost .NET Aspire] -.-> Sql
    AppHost -.-> Nats
    AppHost -.-> Api
    AppHost -.-> Generator
    Generator[Генератор] -- "GET автомобили, механики, виды работ" --> Api
    Generator -- "заказы" --> Nats[(NATS JetStream)]
    Nats --> Api[REST API]
    Api --> Sql[(MS SQL Server)]
    Client[Клиент / Scalar] --> Api
```

![Ресурсы в дашборде Aspire](AutoService/docs/aspire-resources.png)

![Scalar](AutoService/docs/scalar.png)

## Запуск

Нужны .NET 10 SDK и запущенный Docker:

```powershell
dotnet run --project AutoService/src/AutoService.AppHost
```

Тесты:

```powershell
dotnet test AutoService/AutoService.slnx
```

Подробное описание решения — структура проектов, база данных, API, обмен через NATS и тесты — в [AutoService/README.md](AutoService/README.md).
