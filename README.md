# Разработка корпоративных приложений
[Таблица с успеваемостью](https://docs.google.com/spreadsheets/d/1nHewCKHKgS9BqbfIv1GTuropMRdFEIDgqLwYDaufA-U/edit?pli=1&gid=0#gid=0)

## Задание
### Цель
Реализация проекта сервисно-ориентированного приложения.

### Задачи
* Реализация объектно-ориентированной модели данных,
* Изучение реализации серверных приложений на базе WebAPI/OpenAPI,
* Изучение работы с брокерами сообщений,
* Изучение паттернов проектирования,
* Изучение работы со средствами оркестрации на примере .NET Aspire,
* Повторение основ работы с системами контроля версий,
* Unit-тестирование.

**Обязательно**:
* Реализация серверной части на [.NET 10](https://learn.microsoft.com/ru-ru/dotnet/core/whats-new/dotnet-10/overview).
* Реализация серверной части на [ASP.NET](https://dotnet.microsoft.com/ru-ru/apps/aspnet).
* Реализация unit-тестов с использованием [xUnit v3](https://xunit.net/?tabs=cs).
* Использование хранения данных в базе данных согласно варианту задания.
* Оркестрация проектов при помощи [.NET Aspire 13.5](https://learn.microsoft.com/ru-ru/dotnet/aspire/get-started/aspire-overview)
* Реализация сервиса генерации данных при помощи [Bogus](https://github.com/bchavez/Bogus) и его взаимодейсвие с сервером согласно варианту задания.
* Автоматизация тестирования на уровне репозитория через [GitHub Actions](https://docs.github.com/en/actions/learn-github-actions/understanding-github-actions).
* Создание минимальной документации к проекту: страница на GitHub с информацией о задании, скриншоты приложения и прочая информация.

# Служба доставки еды (FoodDelivery) — Вариант 39
## Описание предметной области

В информационной системе службы доставки еды хранятся сведения о ресторанах, категориях блюд, блюдах, клиентах, курьерах и заказах:
* **Блюдо (`Dish`)**: характеризуется названием (`Name`), весом в граммах (`Weight`), ценой (`Price`). Категория блюда является отдельным справочником (`DishCategory`). Блюдо связано с рестораном (`Restaurant`).
* **Категория блюда (`DishCategory`)**: справочник категорий (например: «Пицца», «Суши», «Бургеры», «Салаты»).
* **Ресторан (`Restaurant`)**: содержит сведения о названии (`Name`), адресе (`Address`), рейтинге (`Rating`), часах работы (`WorkingHours`), а также списки блюд меню и оформленных заказов.
* **Клиент (`Customer`)**: характеризуется ФИО (`FullName`), номером телефона (`PhoneNumber`), адресом доставки (`Address`), а также историей заказов.
* **Заказ (`Order`)**: содержит информацию о клиенте (`CustomerId`), ресторане (`RestaurantId`), назначенном курьере (`CourierId`), времени оформления (`CreatedAt`), времени доставки (`DeliveredAt`), адресе доставки (`DeliveryAddress`), статусе (`Status`), способе оплаты (`PaymentMethod`), стоимости доставки (`DeliveryFee`), итоговой сумме (`Total`) и позициях заказа (`Items`). **Используется в качестве контракта.**
* **Позиция заказа (`OrderItem`)**: строка заказа, реализующая отношение «многие-ко-многим» между заказом и блюдами. Содержит ссылку на заказ (`OrderId`), блюдо (`DishId`), заказанное количество (`Quantity`) и цену за единицу на момент оформления (`UnitPrice`).
* **Курьер (`Courier`)**: характеризуется ФИО (`FullName`), номером телефона (`PhoneNumber`), способом передвижения (`Transport`).

## Реализованный функционал

### Объектная модель и модульные тесты
* Разработана доменная модель службы доставки еды (`DishCategory`, `Restaurant`, `Dish`, `Customer`, `Courier`, `Order`, `OrderItem`) и сервис расчёта стоимости `OrderCostCalculator`.
* Подготовлен начальный набор данных `FoodDeliveryData` (не менее 10 экземпляров каждого класса).
* Реализованы модульные тесты аналитических запросов на xUnit v3.

### Серверное приложение REST API
* Реализован базовый обобщённый контроллер `CrudControllerBase<TDto, TCreateUpdateDto, TKey>` со структурированным логированием и обработкой ошибок (`200`, `201`, `204`, `400`, `404`, `500`).
* Реализованы CRUD-контроллеры и вложенные маршруты для получения связанных коллекций:
  * `/api/DishCategory` (и `GET /api/DishCategory/{id}/dishes`)
  * `/api/Restaurant` (и `GET /api/Restaurant/{id}/dishes`, `GET /api/Restaurant/{id}/orders`)
  * `/api/Dish`
  * `/api/Customer` (и `GET /api/Customer/{id}/orders`)
  * `/api/Courier` (и `GET /api/Courier/{id}/orders`)
  * `/api/Order` (и `GET /api/Order/{id}/items`)
  * `/api/OrderItem`
* Реализован контроллер аналитических запросов `/api/Analytics`:
  * `GET /api/Analytics/top-restaurants` — топ ресторанов по количеству заказов;
  * `GET /api/Analytics/orders/min-delivery-time` — список заказов с минимальным временем доставки;
  * `GET /api/Analytics/restaurants/{restaurantId}/customers` — клиенты, заказывавшие в выбранном ресторане, упорядоченные по ФИО;
  * `GET /api/Analytics/categories/summary` — сводная информация о заказах по каждой категории блюд за указанный период;
  * `GET /api/Analytics/customers/max-spend` — клиент, потративший на доставку наибольшую сумму за всё время работы приложения;
  * `GET /api/Analytics/orders/cancelled` — список отменённых заказов;
  * `GET /api/Analytics/dishes/top-delivered` — топ популярных блюд среди доставленных заказов;
  * `GET /api/Analytics/couriers/{courierId}/orders` — заказы курьера за заданный период;
  * `GET /api/Analytics/orders/by-transport` — количество заказов по каждому виду транспорта курьеров.

### ORM (EF Core + MySQL) и оркестрация .NET Aspire
* Хранение данных переведено с In-Memory коллекций на реляционную СУБД **MySQL** (`MySql.EntityFrameworkCore`).
* В `FoodDeliveryDbContext` настроена схема БД через Fluent API: именование таблиц и столбцов приведено к `snake_case`, заданы ограничения длины строк, точность денежных полей `decimal(18,2)`, внешние ключи и первичное заполнение таблиц (`HasData`) из `FoodDeliveryData`.
* Создана миграция `Initial`, которая автоматически применяется при старте приложения в среде разработки (`db.Database.MigrateAsync()`).
* Настроена оркестрация через **.NET Aspire** (`FoodDelivery.AppHost` и `FoodDelivery.ServiceDefaults`): запуск контейнера MySQL с томом данных и передача строки подключения в `FoodDelivery.Api` с ожиданием готовности БД (`WaitFor`).

### Сервис генерации данных (Bogus + потоковый gRPC)
* Описан protobuf-контракт `orders.proto` в `FoodDelivery.Application.Contracts` для серверного потокового gRPC-взаимодействия (`OrderGeneratorService.GetOrderStream`).
* Реализовано отдельное приложение `FoodDelivery.Generator` (без зависимостей от серверных проектов, кроме библиотеки контрактов и `FoodDelivery.ServiceDefaults`), генерирующее заказы с позициями при помощи Bogus (`Faker`, локаль `ru`) и отправляющее их пачками по gRPC-стриму с настраиваемыми параметрами `BatchSize`, `PayloadLimit` и `WaitTime`.
* В `FoodDelivery.Api` реализована фоновая служба `OrderGeneratorGrpcClient` (`BackgroundService`), подключающаяся к генератору через Aspire Service Discovery с обработкой ошибок и повторными попытками, и атомарно сохраняющая полученные пачки заказов с расчётом суммы в MySQL (`CreateBatch` / `CreateRange`).
* В `FoodDelivery.AppHost` добавлен запуск сервиса `fooddelivery-generator` и его связывание с `fooddelivery-api`.

### Клиентское веб-приложение (Blazor WebAssembly)
* Реализовано клиентское SPA-приложение `FoodDelivery.Client` на Blazor WebAssembly (.NET 10), использующее общие DTO из `FoodDelivery.Application.Contracts` и взаимодействующее с `FoodDelivery.Api` по HTTP (`FoodDeliveryApiClient`).
* Реализованы страницы управления всеми сущностями предметной области (просмотр, создание, редактирование, удаление и просмотр связанных коллекций): главная сводка (`/`), заказы и позиции заказов (`/orders`), рестораны (`/restaurants`), блюда (`/dishes`), категории блюд (`/categories`), клиенты (`/customers`), курьеры (`/couriers`), а также интерактивная страница для всех 9 аналитических отчётов (`/analytics`).
* В `FoodDelivery.Api` настроена политика CORS для клиентского приложения, а в `FoodDelivery.AppHost` добавлен запуск `fooddelivery-client` с ожиданием готовности `fooddelivery-api`.


