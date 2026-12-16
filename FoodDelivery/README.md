# Food Delivery

Лабораторная работа 4 по дисциплине «Разработка корпоративных приложений».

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

## Запуск

Установите .NET 10 SDK и запустите Docker. Из корня репозитория выполните:

```powershell
dotnet run --project FoodDelivery/aspire/FoodDelivery.AppHost --launch-profile http
```

В Aspire Dashboard откройте ресурс `food-delivery-api`. Документация API доступна по пути `/scalar`.

При первом запуске API применяет миграцию `InitialCreate`, которая создаёт таблицы и заполняет их начальными данными. MySQL сохраняет данные в томе Docker между запусками.

Aspire запускает Kafka и генератор `food-delivery-generator`. При старте генератор отправляет 50 заказов партиями по 10 с паузой в одну секунду. Параметры находятся в `FoodDelivery.Generator.Kafka/appsettings.json` и проверяются при запуске. Для просмотра топика и сообщений откройте Kafka UI в Aspire Dashboard.

Потребитель в API читает топик `food-delivery-orders` и сохраняет заказы через `IOrderService`. Генератор использует идентификаторы клиентов и ресторанов из начальной миграции. Сохранённые заказы можно посмотреть в `GET /api/orders`.

На чистой базе после первого запуска в `GET /api/orders` будет 90 записей. Из них 40 добавляет начальная миграция, а 50 поступают из Kafka.

![Документация API FoodDelivery в Scalar](docs/scalar.png)
