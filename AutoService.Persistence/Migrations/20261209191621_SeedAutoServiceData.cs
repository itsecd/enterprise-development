using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AutoService.Persistence.Migrations;

/// <inheritdoc />
public partial class SeedAutoServiceData : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.InsertData(
            table: "Clients",
            columns: new[] { "Id", "FullName", "Phone" },
            values: new object[,]
            {
                { 1, "Иванов Алексей Сергеевич", "+7 000 000-00-01" },
                { 2, "Алексеева Мария Игоревна", "+7 000 000-00-02" },
                { 3, "Соколова Елена Викторовна", "+7 000 000-00-03" },
                { 4, "Петров Дмитрий Андреевич", "+7 000 000-00-04" },
                { 5, "Кузнецов Павел Олегович", "+7 000 000-00-05" },
                { 6, "Морозова Анна Романовна", "+7 000 000-00-06" },
                { 7, "Волков Максим Ильич", "+7 000 000-00-07" },
                { 8, "Васильева Ирина Денисовна", "+7 000 000-00-08" },
                { 9, "Никитин Олег Вадимович", "+7 000 000-00-09" },
                { 10, "Орлова Наталья Павловна", null }
            });

        migrationBuilder.InsertData(
            table: "Mechanics",
            columns: new[] { "Id", "Experience", "FullName", "PassportNumber", "Specialization" },
            values: new object[,]
            {
                { 1, 12, "Смирнов Андрей Юрьевич", "0000 000001", 4 },
                { 2, 15, "Попов Виктор Ильич", "0000 000002", 0 },
                { 3, 9, "Егоров Денис Олегович", "0000 000003", 1 },
                { 4, 8, "Павлов Роман Сергеевич", "0000 000004", 2 },
                { 5, 17, "Зайцев Игорь Петрович", "0000 000005", 3 },
                { 6, 6, "Семёнов Артём Львович", "0000 000006", 4 },
                { 7, 11, "Фёдоров Кирилл Олегович", "0000 000007", 0 },
                { 8, 13, "Белов Михаил Игоревич", "0000 000008", 1 },
                { 9, 7, "Комаров Сергей Романович", "0000 000009", 2 },
                { 10, 10, "Жарков Илья Андреевич", "0000 000010", 3 }
            });

        migrationBuilder.InsertData(
            table: "WorkTypes",
            columns: new[] { "Id", "Category", "Cost", "Duration", "Name" },
            values: new object[,]
            {
                { 1, 4, 2400m, new TimeSpan(0, 0, 45, 0, 0), "Замена моторного масла" },
                { 2, 4, 1100m, new TimeSpan(0, 0, 20, 0, 0), "Замена воздушного фильтра" },
                { 3, 4, 3600m, new TimeSpan(0, 1, 15, 0, 0), "Замена тормозных колодок" },
                { 4, 4, 2500m, new TimeSpan(0, 1, 0, 0, 0), "Регулировка углов установки колёс" },
                { 5, 0, 1800m, new TimeSpan(0, 0, 45, 0, 0), "Диагностика двигателя" },
                { 6, 0, 2200m, new TimeSpan(0, 1, 0, 0, 0), "Замена свечей зажигания" },
                { 7, 1, 4800m, new TimeSpan(0, 1, 30, 0, 0), "Замена масла в коробке передач" },
                { 8, 2, 1400m, new TimeSpan(0, 0, 30, 0, 0), "Замена аккумулятора" },
                { 9, 3, 12500m, new TimeSpan(0, 6, 0, 0, 0), "Окраска кузовной детали" },
                { 10, 2, 3200m, new TimeSpan(0, 1, 15, 0, 0), "Замена датчика ABS" }
            });

        migrationBuilder.InsertData(
            table: "Cars",
            columns: new[] { "Id", "Brand", "ClientId", "GovNumber", "Model", "Year" },
            values: new object[,]
            {
                { 1, "Lada", 1, "А101АА163", "Vesta", 2021 },
                { 2, "Škoda", 1, "В202ВВ163", "Rapid", 2019 },
                { 3, "Kia", 2, "Е303ЕЕ163", "Rio", 2018 },
                { 4, "Hyundai", 3, "К404КК163", "Solaris", 2020 },
                { 5, "Volkswagen", 4, "М505ММ163", "Polo", 2017 },
                { 6, "Renault", 5, "Н606НН163", "Logan", 2016 },
                { 7, "Ford", 6, "О707ОО163", "Focus", 2015 },
                { 8, "Toyota", 7, "Р808РР163", "Corolla", 2022 },
                { 9, "Lada", 8, "С909СС163", "Granta", 2023 },
                { 10, "Škoda", 9, "Т110ТТ163", "Octavia", 2020 },
                { 11, "Hyundai", 10, "У211УУ163", "Creta", 2021 }
            });

        migrationBuilder.InsertData(
            table: "Orders",
            columns: new[] { "Id", "CarId", "ClientId", "IssueDate", "MechanicId", "ReceiptDate" },
            values: new object[,]
            {
                { 1, 4, 3, new DateTime(2026, 9, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, new DateTime(2026, 9, 2, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                { 2, 1, 1, null, 2, new DateTime(2026, 9, 30, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                { 3, 6, 5, new DateTime(2026, 9, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, new DateTime(2026, 9, 11, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                { 4, 1, 1, new DateTime(2026, 8, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, new DateTime(2026, 8, 30, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                { 5, 3, 2, new DateTime(2026, 9, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, new DateTime(2026, 9, 5, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                { 6, 2, 1, new DateTime(2026, 9, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, new DateTime(2026, 9, 14, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                { 7, 5, 4, new DateTime(2026, 9, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                { 8, 7, 6, new DateTime(2026, 9, 13, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, new DateTime(2026, 9, 12, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                { 9, 8, 7, new DateTime(2026, 9, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, new DateTime(2026, 9, 15, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                { 10, 9, 8, new DateTime(2026, 9, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, new DateTime(2026, 9, 16, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                { 11, 3, 2, new DateTime(2026, 8, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, new DateTime(2026, 8, 29, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                { 12, 10, 9, new DateTime(2026, 9, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), 7, new DateTime(2026, 9, 17, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                { 13, 11, 10, new DateTime(2026, 9, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 8, new DateTime(2026, 9, 19, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                { 14, 4, 3, null, 6, new DateTime(2026, 10, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                { 15, 7, 6, new DateTime(2026, 9, 26, 0, 0, 0, 0, DateTimeKind.Unspecified), 9, new DateTime(2026, 9, 25, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                { 16, 9, 8, new DateTime(2026, 9, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), 6, new DateTime(2026, 9, 8, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                { 17, 8, 7, new DateTime(2026, 9, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), 10, new DateTime(2026, 9, 26, 0, 0, 0, 0, DateTimeKind.Unspecified) }
            });

        migrationBuilder.InsertData(
            table: "OrderWorkTypes",
            columns: new[] { "OrderId", "WorkTypeId" },
            values: new object[,]
            {
                { 1, 1 },
                { 1, 2 },
                { 2, 5 },
                { 2, 6 },
                { 3, 7 },
                { 4, 1 },
                { 4, 3 },
                { 4, 4 },
                { 5, 1 },
                { 5, 2 },
                { 5, 3 },
                { 6, 2 },
                { 6, 3 },
                { 7, 5 },
                { 8, 8 },
                { 8, 10 },
                { 9, 9 },
                { 10, 1 },
                { 10, 2 },
                { 10, 4 },
                { 11, 5 },
                { 12, 5 },
                { 12, 6 },
                { 13, 7 },
                { 14, 1 },
                { 14, 2 },
                { 15, 8 },
                { 16, 1 },
                { 16, 3 },
                { 17, 9 }
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(
            table: "OrderWorkTypes",
            keyColumns: new[] { "OrderId", "WorkTypeId" },
            keyValues: new object[] { 1, 1 });

        migrationBuilder.DeleteData(
            table: "OrderWorkTypes",
            keyColumns: new[] { "OrderId", "WorkTypeId" },
            keyValues: new object[] { 1, 2 });

        migrationBuilder.DeleteData(
            table: "OrderWorkTypes",
            keyColumns: new[] { "OrderId", "WorkTypeId" },
            keyValues: new object[] { 2, 5 });

        migrationBuilder.DeleteData(
            table: "OrderWorkTypes",
            keyColumns: new[] { "OrderId", "WorkTypeId" },
            keyValues: new object[] { 2, 6 });

        migrationBuilder.DeleteData(
            table: "OrderWorkTypes",
            keyColumns: new[] { "OrderId", "WorkTypeId" },
            keyValues: new object[] { 3, 7 });

        migrationBuilder.DeleteData(
            table: "OrderWorkTypes",
            keyColumns: new[] { "OrderId", "WorkTypeId" },
            keyValues: new object[] { 4, 1 });

        migrationBuilder.DeleteData(
            table: "OrderWorkTypes",
            keyColumns: new[] { "OrderId", "WorkTypeId" },
            keyValues: new object[] { 4, 3 });

        migrationBuilder.DeleteData(
            table: "OrderWorkTypes",
            keyColumns: new[] { "OrderId", "WorkTypeId" },
            keyValues: new object[] { 4, 4 });

        migrationBuilder.DeleteData(
            table: "OrderWorkTypes",
            keyColumns: new[] { "OrderId", "WorkTypeId" },
            keyValues: new object[] { 5, 1 });

        migrationBuilder.DeleteData(
            table: "OrderWorkTypes",
            keyColumns: new[] { "OrderId", "WorkTypeId" },
            keyValues: new object[] { 5, 2 });

        migrationBuilder.DeleteData(
            table: "OrderWorkTypes",
            keyColumns: new[] { "OrderId", "WorkTypeId" },
            keyValues: new object[] { 5, 3 });

        migrationBuilder.DeleteData(
            table: "OrderWorkTypes",
            keyColumns: new[] { "OrderId", "WorkTypeId" },
            keyValues: new object[] { 6, 2 });

        migrationBuilder.DeleteData(
            table: "OrderWorkTypes",
            keyColumns: new[] { "OrderId", "WorkTypeId" },
            keyValues: new object[] { 6, 3 });

        migrationBuilder.DeleteData(
            table: "OrderWorkTypes",
            keyColumns: new[] { "OrderId", "WorkTypeId" },
            keyValues: new object[] { 7, 5 });

        migrationBuilder.DeleteData(
            table: "OrderWorkTypes",
            keyColumns: new[] { "OrderId", "WorkTypeId" },
            keyValues: new object[] { 8, 8 });

        migrationBuilder.DeleteData(
            table: "OrderWorkTypes",
            keyColumns: new[] { "OrderId", "WorkTypeId" },
            keyValues: new object[] { 8, 10 });

        migrationBuilder.DeleteData(
            table: "OrderWorkTypes",
            keyColumns: new[] { "OrderId", "WorkTypeId" },
            keyValues: new object[] { 9, 9 });

        migrationBuilder.DeleteData(
            table: "OrderWorkTypes",
            keyColumns: new[] { "OrderId", "WorkTypeId" },
            keyValues: new object[] { 10, 1 });

        migrationBuilder.DeleteData(
            table: "OrderWorkTypes",
            keyColumns: new[] { "OrderId", "WorkTypeId" },
            keyValues: new object[] { 10, 2 });

        migrationBuilder.DeleteData(
            table: "OrderWorkTypes",
            keyColumns: new[] { "OrderId", "WorkTypeId" },
            keyValues: new object[] { 10, 4 });

        migrationBuilder.DeleteData(
            table: "OrderWorkTypes",
            keyColumns: new[] { "OrderId", "WorkTypeId" },
            keyValues: new object[] { 11, 5 });

        migrationBuilder.DeleteData(
            table: "OrderWorkTypes",
            keyColumns: new[] { "OrderId", "WorkTypeId" },
            keyValues: new object[] { 12, 5 });

        migrationBuilder.DeleteData(
            table: "OrderWorkTypes",
            keyColumns: new[] { "OrderId", "WorkTypeId" },
            keyValues: new object[] { 12, 6 });

        migrationBuilder.DeleteData(
            table: "OrderWorkTypes",
            keyColumns: new[] { "OrderId", "WorkTypeId" },
            keyValues: new object[] { 13, 7 });

        migrationBuilder.DeleteData(
            table: "OrderWorkTypes",
            keyColumns: new[] { "OrderId", "WorkTypeId" },
            keyValues: new object[] { 14, 1 });

        migrationBuilder.DeleteData(
            table: "OrderWorkTypes",
            keyColumns: new[] { "OrderId", "WorkTypeId" },
            keyValues: new object[] { 14, 2 });

        migrationBuilder.DeleteData(
            table: "OrderWorkTypes",
            keyColumns: new[] { "OrderId", "WorkTypeId" },
            keyValues: new object[] { 15, 8 });

        migrationBuilder.DeleteData(
            table: "OrderWorkTypes",
            keyColumns: new[] { "OrderId", "WorkTypeId" },
            keyValues: new object[] { 16, 1 });

        migrationBuilder.DeleteData(
            table: "OrderWorkTypes",
            keyColumns: new[] { "OrderId", "WorkTypeId" },
            keyValues: new object[] { 16, 3 });

        migrationBuilder.DeleteData(
            table: "OrderWorkTypes",
            keyColumns: new[] { "OrderId", "WorkTypeId" },
            keyValues: new object[] { 17, 9 });

        migrationBuilder.DeleteData(
            table: "Orders",
            keyColumn: "Id",
            keyValue: 1);

        migrationBuilder.DeleteData(
            table: "Orders",
            keyColumn: "Id",
            keyValue: 2);

        migrationBuilder.DeleteData(
            table: "Orders",
            keyColumn: "Id",
            keyValue: 3);

        migrationBuilder.DeleteData(
            table: "Orders",
            keyColumn: "Id",
            keyValue: 4);

        migrationBuilder.DeleteData(
            table: "Orders",
            keyColumn: "Id",
            keyValue: 5);

        migrationBuilder.DeleteData(
            table: "Orders",
            keyColumn: "Id",
            keyValue: 6);

        migrationBuilder.DeleteData(
            table: "Orders",
            keyColumn: "Id",
            keyValue: 7);

        migrationBuilder.DeleteData(
            table: "Orders",
            keyColumn: "Id",
            keyValue: 8);

        migrationBuilder.DeleteData(
            table: "Orders",
            keyColumn: "Id",
            keyValue: 9);

        migrationBuilder.DeleteData(
            table: "Orders",
            keyColumn: "Id",
            keyValue: 10);

        migrationBuilder.DeleteData(
            table: "Orders",
            keyColumn: "Id",
            keyValue: 11);

        migrationBuilder.DeleteData(
            table: "Orders",
            keyColumn: "Id",
            keyValue: 12);

        migrationBuilder.DeleteData(
            table: "Orders",
            keyColumn: "Id",
            keyValue: 13);

        migrationBuilder.DeleteData(
            table: "Orders",
            keyColumn: "Id",
            keyValue: 14);

        migrationBuilder.DeleteData(
            table: "Orders",
            keyColumn: "Id",
            keyValue: 15);

        migrationBuilder.DeleteData(
            table: "Orders",
            keyColumn: "Id",
            keyValue: 16);

        migrationBuilder.DeleteData(
            table: "Orders",
            keyColumn: "Id",
            keyValue: 17);

        migrationBuilder.DeleteData(
            table: "WorkTypes",
            keyColumn: "Id",
            keyValue: 1);

        migrationBuilder.DeleteData(
            table: "WorkTypes",
            keyColumn: "Id",
            keyValue: 2);

        migrationBuilder.DeleteData(
            table: "WorkTypes",
            keyColumn: "Id",
            keyValue: 3);

        migrationBuilder.DeleteData(
            table: "WorkTypes",
            keyColumn: "Id",
            keyValue: 4);

        migrationBuilder.DeleteData(
            table: "WorkTypes",
            keyColumn: "Id",
            keyValue: 5);

        migrationBuilder.DeleteData(
            table: "WorkTypes",
            keyColumn: "Id",
            keyValue: 6);

        migrationBuilder.DeleteData(
            table: "WorkTypes",
            keyColumn: "Id",
            keyValue: 7);

        migrationBuilder.DeleteData(
            table: "WorkTypes",
            keyColumn: "Id",
            keyValue: 8);

        migrationBuilder.DeleteData(
            table: "WorkTypes",
            keyColumn: "Id",
            keyValue: 9);

        migrationBuilder.DeleteData(
            table: "WorkTypes",
            keyColumn: "Id",
            keyValue: 10);

        migrationBuilder.DeleteData(
            table: "Cars",
            keyColumn: "Id",
            keyValue: 1);

        migrationBuilder.DeleteData(
            table: "Cars",
            keyColumn: "Id",
            keyValue: 2);

        migrationBuilder.DeleteData(
            table: "Cars",
            keyColumn: "Id",
            keyValue: 3);

        migrationBuilder.DeleteData(
            table: "Cars",
            keyColumn: "Id",
            keyValue: 4);

        migrationBuilder.DeleteData(
            table: "Cars",
            keyColumn: "Id",
            keyValue: 5);

        migrationBuilder.DeleteData(
            table: "Cars",
            keyColumn: "Id",
            keyValue: 6);

        migrationBuilder.DeleteData(
            table: "Cars",
            keyColumn: "Id",
            keyValue: 7);

        migrationBuilder.DeleteData(
            table: "Cars",
            keyColumn: "Id",
            keyValue: 8);

        migrationBuilder.DeleteData(
            table: "Cars",
            keyColumn: "Id",
            keyValue: 9);

        migrationBuilder.DeleteData(
            table: "Cars",
            keyColumn: "Id",
            keyValue: 10);

        migrationBuilder.DeleteData(
            table: "Cars",
            keyColumn: "Id",
            keyValue: 11);

        migrationBuilder.DeleteData(
            table: "Mechanics",
            keyColumn: "Id",
            keyValue: 1);

        migrationBuilder.DeleteData(
            table: "Mechanics",
            keyColumn: "Id",
            keyValue: 2);

        migrationBuilder.DeleteData(
            table: "Mechanics",
            keyColumn: "Id",
            keyValue: 3);

        migrationBuilder.DeleteData(
            table: "Mechanics",
            keyColumn: "Id",
            keyValue: 4);

        migrationBuilder.DeleteData(
            table: "Mechanics",
            keyColumn: "Id",
            keyValue: 5);

        migrationBuilder.DeleteData(
            table: "Mechanics",
            keyColumn: "Id",
            keyValue: 6);

        migrationBuilder.DeleteData(
            table: "Mechanics",
            keyColumn: "Id",
            keyValue: 7);

        migrationBuilder.DeleteData(
            table: "Mechanics",
            keyColumn: "Id",
            keyValue: 8);

        migrationBuilder.DeleteData(
            table: "Mechanics",
            keyColumn: "Id",
            keyValue: 9);

        migrationBuilder.DeleteData(
            table: "Mechanics",
            keyColumn: "Id",
            keyValue: 10);

        migrationBuilder.DeleteData(
            table: "Clients",
            keyColumn: "Id",
            keyValue: 1);

        migrationBuilder.DeleteData(
            table: "Clients",
            keyColumn: "Id",
            keyValue: 2);

        migrationBuilder.DeleteData(
            table: "Clients",
            keyColumn: "Id",
            keyValue: 3);

        migrationBuilder.DeleteData(
            table: "Clients",
            keyColumn: "Id",
            keyValue: 4);

        migrationBuilder.DeleteData(
            table: "Clients",
            keyColumn: "Id",
            keyValue: 5);

        migrationBuilder.DeleteData(
            table: "Clients",
            keyColumn: "Id",
            keyValue: 6);

        migrationBuilder.DeleteData(
            table: "Clients",
            keyColumn: "Id",
            keyValue: 7);

        migrationBuilder.DeleteData(
            table: "Clients",
            keyColumn: "Id",
            keyValue: 8);

        migrationBuilder.DeleteData(
            table: "Clients",
            keyColumn: "Id",
            keyValue: 9);

        migrationBuilder.DeleteData(
            table: "Clients",
            keyColumn: "Id",
            keyValue: 10);
    }
}
