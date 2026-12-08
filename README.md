# BeautySalon

Лабораторная работа № 4. Вариант 4. «Салон красоты»

Реализован генератор клиентских записей на Bogus и очередь сообщений RabbitMQ

Хранение данных осуществляется в базе данных MySQL

## Структура проекта

### BeautySalon.Domain

Основной проект с классами предметной области.

#### Entities

- `Person` — базовый класс для клиента и мастера.
- `Client` — клиент салона.
- `Master` — мастер, оказывающий услуги.
- `Services` — услуга салона и её стоимость.
- `Appointment` — запись клиента на услугу к мастеру.

#### Data

- `DataSeeder` — тестовые данные проекта.

Содержит:
- 10 мастеров;
- 10 клиентов;
- 10 услуг;
- 14 записей.

---

### BeautySalon.Tests

Проект с unit-тестами.

#### BeautySalonTests

Класс с тестами с LINQ-запросами и проверками результатов.

#### Тесты

##### GetMastersWithExperienceAtLeastFiveYears

Находит всех мастеров, стаж работы которых не менее 5 лет.

##### GetFreeSlotsForSelectedMaster

Находит свободные окошки выбранного мастера — промежутки времени между двумя соседними записями на услугу.

##### GetTopFivePopularServices

Находит топ-5 наиболее популярных услуг.

Используется группировка по услуге и подсчёт количества записей.

##### GetNumberOfRepeatClientAppointmentsForLastMonth

Определяет количество повторных записей клиентов за последний месяц.

##### GetClientsRegisteredWithSeveralMasters

Находит клиентов, записанных к нескольким разным мастерам, упорядоченных по дате рождения.

---

### BeautySalon.Shared

Проект с общими enum значениями

- `Gender` — пол.

Возможные значения:
- `Male`
- `Female`

---

### BeautySalon.Infrastructure.InMemory

Проект с репозиториями инфраструктуры.

---

### BeautySalon.Application 

Проект с бизнес-логикой приложения.

---

### BeautySalon.API

ASP.NET Core Web API

---

### BeautySalon.Application.Contracts

Проект с DTO для запросов к сущностям и интерфейсами сервисов.

---

### BeautySalon.Infrastructure.EfCore

Проект с EF Core репозиториями для сущностей и контекстом базы данных.

---

### BeautySalon.ServiceDefaults

Проект - библиотека общих настроек для сервисов, содержит телеметрию, эндпоинты `/health` и `/alive`.

---

### BeautySalon.AppHost

Проект - оркестратор приложения, запускающий все остальные проекты.

---

### BeautySalon.Infrastructure.RabbitMQ

Проект - консьюмер сгенерированных записей на Api.

---

### BeautySalon.Generator

Проект - генератор записей на Bogus.

---

### BeautySalon.Generator.RabbitMQ

Проект - продюсер сгенерированных записей в очередь RabbitMQ.
