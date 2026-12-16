# Лабораторная 4 — инфраструктура

Вариант 80. Генератор записей салона красоты получает список клиентов, специалистов и услуг из API и создаёт записи с помощью Bogus. NATS JetStream передаёт их серверу, который проверяет расписание и сохраняет запись в MS SQL Server.

## Запуск

Запусти Docker Desktop. Из корня решения выполни команды.

```powershell
dotnet dev-certs https --trust
dotnet run --project BeautySalon.AppHost
```

В Aspire открой ресурс `api` и перейди по пути `/api/appointments`. На чистой базе сначала 35 записей. Генератор отправляет пять записей на будущие даты и завершает работу. Количество можно задать в `BeautySalon.Generator/appsettings.json`.

Для проверки на временной базе в отдельном окне PowerShell установи `$env:UseDataVolumes = 'false'` перед запуском. В обычном режиме SQL Server и NATS используют тома Docker.

Для просмотра сообщений открой `nui` и добавь подключение к `nats://nats:4222`. Имя пользователя и пароль возьми из строки подключения к NATS в панели Aspire. В потоке `BEAUTY_SALON` находятся сообщения с темой `beauty-salon.appointments.generated`.

## Обработка сообщений

- Генератор повторяет подключение к NATS и подтверждает публикацию через JetStream.
- API сохраняет запись и идентификатор сообщения в одной транзакции. Повторная доставка того же сообщения не создаёт вторую запись.
- Потребитель подтверждает сохранённое сообщение. Некорректные данные и конфликт расписания завершают обработку этого сообщения. При сбое сохранения JetStream повторяет доставку.

```powershell
dotnet test --configuration Release
dotnet tool restore
dotnet ef migrations has-pending-model-changes --project BeautySalon.Infrastructure --startup-project BeautySalon.Infrastructure
```
