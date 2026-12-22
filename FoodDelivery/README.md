# Food Delivery

Лабораторная работа 5 по дисциплине «Разработка корпоративных приложений».

## Вариант

78

## Предметная область

Служба доставки еды.

## Технологии

- C#
- .NET 10
- ASP.NET Core
- Entity Framework Core
- xUnit v3
- MySQL
- Apache Kafka
- Bogus
- .NET Aspire
- Blazor WebAssembly и MudBlazor

## Запуск

Установите .NET 10 SDK и запустите Docker. Из корня репозитория выполните:

```powershell
dotnet run --project FoodDelivery/aspire/FoodDelivery.AppHost --launch-profile http
```

В Aspire Dashboard откройте ресурс `food-delivery-wasm`. На странице заказов можно создать заказ, открыть его по номеру и добавить блюда выбранного ресторана. В меню доступны справочники и все пять отчётов. Документация сервера доступна у ресурса `food-delivery-api` по пути `/scalar`.

При первом запуске API применяет миграции, создаёт таблицы и заполняет их начальными данными. MySQL сохраняет данные в томе Docker между запусками.

Aspire запускает Kafka и генератор `food-delivery-generator`. При старте генератор отправляет 50 заказов партиями по 10 с паузой в одну секунду. Параметры находятся в `FoodDelivery.Generator.Kafka/appsettings.json` и проверяются при запуске. Для просмотра топика и сообщений откройте Kafka UI в Aspire Dashboard.

Потребитель в API читает топик `food-delivery-orders` и сохраняет заказы через `IOrderService`. Генератор использует идентификаторы клиентов и ресторанов из начальной миграции. Сохранённые заказы можно посмотреть в `GET /api/orders`.

На чистой базе после первого запуска в `GET /api/orders` будет 90 записей. Из них 40 добавляет начальная миграция, а 50 поступают из Kafka.

## Клиент API

NSwag генерирует клиент во время сборки по `FoodDelivery.Wasm/Api/openapi.json`. Чтобы обновить описание после изменений на сервере, запустите API и сохраните ответ в этот файл из корня репозитория.

```powershell
Invoke-WebRequest http://localhost:5080/openapi/v1.json -OutFile FoodDelivery/FoodDelivery.Wasm/Api/openapi.json
```

При локальном запуске API доступен на `http://localhost:5080`, а браузерный клиент — на `http://localhost:5090`. Адрес API указан в `FoodDelivery.Wasm/wwwroot/appsettings.json`.
