# Разработка корпоративных приложений
[Таблица с успеваемостью](https://docs.google.com/spreadsheets/d/1nHewCKHKgS9BqbfIv1GTuropMRdFEIDgqLwYDaufA-U/edit?pli=1&gid=0#gid=0)

## Лабораторная 4. «Инфраструктура» - Реализация сервиса генерации данных
Добавлен отдельный gRPC-генератор рейсов. Он передаёт контракты серверным потоковым вызовом, а API сохраняет полученные рейсы в SQL Server.
Также необходимо настроить оркестратор Aspire на запуск сервера и базы данных.

Вариант: Транспортная компания
БД: MS SQL Server

### Запуск
```bash
dotnet run --project src/TransportCompany.AppHost/TransportCompany.AppHost.csproj

# либо

dotnet test
```

### Результаты
Запуск Aspire
![Запуск Aspire](assets/aspire-run.png)
