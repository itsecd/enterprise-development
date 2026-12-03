# Разработка корпоративных приложений

## Лабораторная работа №4

Вариант 60: Предметная область - гостиница

## Используемые технологии

- C#
- .NET 10
- ASP.NET Core
- Entity Framework Core
- MySQL
- RabbitMQ
- Bogus
- .NET Aspire
- Docker
- xUnit v3
- LINQ
- Scalar
- GitHub Actions

## Ход работы

Для выполнения работы к ранее созданным проектам в [л/р №1](https://github.com/DANILA21-3/enterprise-development/tree/lab1), [л/р №2](https://github.com/DANILA21-3/enterprise-development/tree/lab2) и [л/р №3](https://github.com/DANILA21-3/enterprise-development/tree/lab3) был дополнительно создан следующий проект:

- **Hotel.Generator** - прооект, созданный для генерации сообщений с бронированиями при помощи `Bogus` и отправки их в брокер сообщений.

## Что было сделано

На основе третьей лабораторной работы была реализована передача запросов между сервисом генерации данных и API благодаря брокеру сообщений *RabbitMQ*.

### 1. Генерация данных

В проекте `Hotel.Generator`(`Worker.cs`) настроена генерация новых бронирований благодаря `Bogus`. Каждые 5 секунд создается запрос со случайными данными, переводится в JSON и отправляется в очередь `hotel-bookings`.

### 2. Получение сообщений из очереди

На стороне `Hotel.API` за чтение очереди отвечает `RabbitMqConsumer`. Он обрабатывает `hotel-bookings`, переводит входящий JSON в `BookingRequest` и сохраняет запись в MySQL.

### 3. Оркестрация через .NET Aspire

В `Hotel.AppHost` добавлен запуск контейнера *RabbitMQ* с веб-интерфейсом для отслеживания очередей и самого сервиса `hotel-generator`, который стартует после полной готовности брокера.


## Структура проекта

В конце работы получены проекты со следующей структурой:

<p align="center">
  Скриншот №1:<br>
  <img width="509" height="775" alt="image" src="https://github.com/user-attachments/assets/0cd4e617-cdb1-4d9a-8767-776778541112" />
  <br><br>
</p>

Структуру остальных проектов можно посмотреть в [л/р №3](https://github.com/DANILA21-3/enterprise-development/tree/lab3)

## Инструкция к запуску

Для запуска проекта необходимо:

1. Установить **.NET SDK 10** и **Docker Desktop**.
2. Запустить **Docker Desktop** и дождаться, пока он полностью прогрузится.
3. Открыть солюшен `Hotel.slnx` в `Visual Studio`, выбрать стартовым проектом **`Hotel.AppHost`** и нажать **F5**.
4. После сборки в браузере откроется страница **.NET Aspire**. Нужно подождать несколько секунд, пока `mysql`, `hoteldb`, `messaging`, `hotel-api` и `hotel-generator` перейдут в зеленый статус `Running`:

<p align="center">
  <img width="949" height="396" alt="image" src="https://github.com/user-attachments/assets/08a1f5f0-9ea7-478a-8d00-d4598136b180" />
</p>

## Проверка работы

Чтобы убедиться, что всё работает верно, можно выполнить следующие действия:

1. Открыть **Console** у `hotel-generator` и `hotel-api`, чтобы проследить отправку бронирований в очередь и их сохранение в базу данных:

<p align="center">
 <img width="892" height="282" alt="image" src="https://github.com/user-attachments/assets/20df1c15-f28b-4508-85df-9d671cb896c0" />
</p>

<p align="center">
 <img width="1327" height="483" alt="image" src="https://github.com/user-attachments/assets/2f9f52a0-c4b1-4cc6-9ae6-fef39274e144" />
</p>

2. Перейти в интерфейс **Scalar** по ссылке напротив `hotel-api` и отправить запрос `GET /api/bookings`. В результате запроса на текущий момент отображен JSON-файл с 3278 строками, который получился таким объемным благодаря генератору данных:

<p align="center">
  <img width="1385" height="825" alt="image" src="https://github.com/user-attachments/assets/3df2fceb-9045-4294-b8d2-9005c738aeec" />
</p>
