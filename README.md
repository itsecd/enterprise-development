# Лабораторная работа №5

Учебный проект в рамках курса «Разработка корпоративных приложений».

**Выполнил:** Щанкин Александр Сергеевич  
**Группа:** 6411  
**Вариант:** 31 (Химчистка | MySQL | RabbitMQ | Blazor WebAssembly)  
**Стек технологий:** C# 13 / .NET 10, Blazor WebAssembly, ASP.NET Core Web API, Entity Framework Core, MySQL, RabbitMQ, Bogus, .NET Aspire, OpenAPI 3.1, xUnit v3

---

## Описание

В рамках пятой лабораторной работы реализовано клиентское веб-приложение на базе **Blazor WebAssembly** (`DryCleaning.Web`), обеспечивающее пользовательский интерфейс для работы с информационной системой химчистки и интегрированное в общую оркестрацию **.NET Aspire**.

### Основные изменения:
* **Web (`DryCleaning.Web`):** Разработано клиентское SPA-приложение на **Blazor WebAssembly**, взаимодействующее с серверным REST API через типизированный HTTP-сервис `DryCleaningApiClient` и общие контракты `DryCleaning.Contracts`.
* **Управление справочниками и заказами (CRUD):** Реализованы страницы с поддержкой просмотра, создания, редактирования и удаления записей для всех сущностей предметной области:
  * **Заказы (`/orders`):** оформление заказов, назначение сроков выполнения и отслеживание статусов.
  * **Клиенты (`/clients`):** ведение базы клиентов и контактных данных.
  * **Изделия (`/items`):** управление каталогом изделий и материалов с привязкой к категориям.
  * **Категории (`/categories`):** настройка категорий изделий, рекомендуемых видов чистки и стоимости услуг.
* **Аналитика (`/analytics`):** Реализована панель аналитических отчетов.
* **API (`DryCleaning.Api`):** Настроена политика **CORS** (`AllowBlazorClient`) для безопасного выполнения кросс-доменных HTTP-запросов из браузера к конечным точкам Web API.
* **AppHost (.NET Aspire):** Проект `DryCleaning.Web` добавлен в распределенное приложение `DryCleaning.AppHost` с привязкой к сервису `drycleaning-api` (`.WithReference(api).WaitFor(api)`).

---

## Архитектура и схема взаимодействия

```text
[DryCleaning.Web (Blazor WASM)] ──(REST / JSON)──> [DryCleaning.Api] ──> [MySQL]
                                                          ^
[DryCleaning.Generator (Bogus)] ──> [RabbitMQ] ───────────┘
```

---

## Запуск

1. **Запуск всей системы через .NET Aspire:**
   Назначить проект **`DryCleaning.AppHost`** запускаемым и выполнить:
   ```bash
   dotnet run --project DryCleaning/DryCleaning.AppHost/DryCleaning.AppHost.csproj
   ```
   После запуска в **Aspire Dashboard** будут доступны:
   * Клиентское веб-приложение **DryCleaning.Web** (Blazor WebAssembly).
   * Документация API **Scalar**.
   * Веб-интерфейс **RabbitMQ Management**.
   * Логи работы генератора заказов, консьюмера, API и клиента.

2. **Запуск модульных тестов:**
   ```bash
   dotnet test DryCleaning/DryCleaning.sln
   ```
