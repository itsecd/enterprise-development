# Лабораторная работа №5

## Предметная область: Гостиница

## Описание проекта
В рамках 5-й лабораторной работы реализован веб-клиент на базе **Blazor WebAssembly**.
Реализованы отдельные страницы для просмотра записей в таблицах БД. Сделаны страницы для добавления и редактирования записей.
Сделана особая страница с просмотром аналитических запросов БД.

## Стек технологий
*   **Платформа:** .NET 10, ASP.NET Core Web API
*   **ORM:** Entity Framework Core (провайдер Microting для MySQL)
*   **База данных:** MySQL
*   **Оркестрация:** .NET Aspire
*   **Шина данных:** gRPC
*   **Генерация данных:** Bogus
*   **Тестирование:** xUnit v3, Aspire.Hosting.Testing
*   **CI/CD:** GitHub Actions (автоматический запуск тестов)
*   **Web-UI:** Blazor WebAssembly


## Архитектура решения
Проект разделен на слои для обеспечения слабой связанности:
*   `Hotel.Domain` — сущности и интерфейсы репозиториев.
*   `Hotel.Domain.Shared` — общие перечисления (Enums).
*   `Hotel.Application.Contracts` — DTO, интерфейсы сервисов и `.proto` файл для gRPC.
*   `Hotel.Application` — бизнес-логика (сервисы) и мапперы.
*   `Hotel.Infrastructure` — реализация `DbContext`, репозиториев и миграции EF Core.
*   `Hotel.WebAPI` — REST-контроллеры, реализация gRPC-сервера.
*   `Hotel.Generator` — логика генерации случайных данных (Bogus).
*   `Hotel.Generator.Grpc.Host` — приложение-клиент, отправляющее данные по gRPC.
*   `Hotel.MigrationService` — фоновый сервис для накатывания миграций при старте.
*   `Hotel.AppHost` — оркестратор Aspire.
*   `Hotel.IntegrationTests` — интеграционные тесты, поднимающие всю систему целиком.
*   `Hotel.ClientUI` — Веб-клиент на Blazor WebAssembly с реализацией просмотра и редактирования.

## Реализованный функционал

1.  **Web-Клиент:** UI на Blazor WebAssembly.
2.  **Страницы просмотра и редактирования:** Возможность манипулировать всеми данными БД.
4.  **Страница Аналитических запросов:** Просмотр особых запросов к БД.

## Запуск проекта

Для запуска всей системы достаточно запустить проект **`Hotel.AppHost`**. 
В .NET Aspire откроется дашборд, где можно наблюдать за логами и состоянием всех сервисов. 
По ссылке на дашборде можно открыть Web-Клиента.

## Запуск тестов
UnitTests:
```bash
dotnet test --project Tests/Hotel.Tests/Hotel.Tests.csproj --no-build --verbosity normal
```
IntegratonTests:
```bash
dotnet test --project Tests/Hotel.IntegrationTests/Hotel.IntegrationTests.csproj --no-build --verbosity normal
```