using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DryCleaning.Infrastructure.Postgres.Migrations
{
    /// <inheritdoc />
    public partial class SeedInitialData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "CategoryName", "Price", "RecommendedCleaningType" },
                values: new object[,]
                {
                    { 1, "Одежда", 1500m, 0 },
                    { 2, "Обувь", 1000m, 1 },
                    { 3, "Аксессуары", 2500m, 2 },
                    { 4, "Ковры", 3000m, 1 },
                    { 5, "Шторы", 4500m, 2 },
                    { 6, "Постельное", 3500m, 1 },
                    { 7, "Вечерняя одежда", 4000m, 0 },
                    { 8, "Мягкие игрушки", 5000m, 3 },
                    { 9, "Рубашки", 900m, 4 },
                    { 10, "Футболки", 1200m, 4 }
                });

            migrationBuilder.InsertData(
                table: "Clients",
                columns: new[] { "ClientId", "FullName", "PhoneNumber" },
                values: new object[,]
                {
                    { 1, "Александр Кузнецов", "+7 927 416 5823" },
                    { 2, "Антон Смирнов", "+7 919 813 0876" },
                    { 3, "Данила Морозов", "+7 918 191 4883" },
                    { 4, "Матвей Бобров", "+7 902 815 7491" },
                    { 5, "Михаил Волков", "+7 918 915 9235" },
                    { 6, "Дмитрий Морсов", "+7 992 652 9123" },
                    { 7, "Александр Мельник", "+7 924 639 8195" },
                    { 8, "Ольга Новикова", "+7 987 429 3065" },
                    { 9, "Алексей Попов", "+7 905 736 2184" },
                    { 10, "Мария Васильева", "+7 919 582 6473" }
                });

            migrationBuilder.InsertData(
                table: "Items",
                columns: new[] { "ItemId", "CategoryId", "Material", "Name" },
                values: new object[,]
                {
                    { 1, 1, "Шерсть", "Пальто" },
                    { 2, 2, "Кожа", "Кожаные ботинки" },
                    { 3, 3, "Кожа", "Кожаный ремень" },
                    { 4, 4, "Шерсть", "Ковер в спальню" },
                    { 5, 5, "Бархат", "Бархатные шторы" },
                    { 6, 6, "Шёлк", "Наволочка на подушку" },
                    { 7, 7, "Шёлк", "Вечернее платье" },
                    { 8, 8, "Плюш", "Плюшевый мишка" },
                    { 9, 9, "Хлопок", "Белая рубашка" },
                    { 10, 10, "Синтетика", "Черная футболка" }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "Id", "AcceptDate", "ClientId", "CompletedDate", "ItemId", "ProcessingDays", "Status" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 9, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, null, 1, 10, 1 },
                    { 2, new DateTime(2026, 8, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, new DateTime(2026, 8, 6, 0, 0, 0, 0, DateTimeKind.Utc), 1, 5, 3 },
                    { 3, new DateTime(2026, 7, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, new DateTime(2026, 7, 5, 0, 0, 0, 0, DateTimeKind.Utc), 6, 4, 2 },
                    { 4, new DateTime(2026, 6, 1, 0, 0, 0, 0, DateTimeKind.Utc), 1, new DateTime(2026, 6, 7, 0, 0, 0, 0, DateTimeKind.Utc), 6, 6, 3 },
                    { 5, new DateTime(2026, 5, 1, 0, 0, 0, 0, DateTimeKind.Utc), 2, new DateTime(2026, 5, 6, 0, 0, 0, 0, DateTimeKind.Utc), 1, 5, 3 },
                    { 6, new DateTime(2026, 4, 1, 0, 0, 0, 0, DateTimeKind.Utc), 2, new DateTime(2026, 4, 7, 0, 0, 0, 0, DateTimeKind.Utc), 1, 6, 3 },
                    { 7, new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Utc), 2, null, 6, 7, 1 },
                    { 8, new DateTime(2026, 9, 10, 0, 0, 0, 0, DateTimeKind.Utc), 3, new DateTime(2026, 9, 13, 0, 0, 0, 0, DateTimeKind.Utc), 4, 3, 2 },
                    { 9, new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), 3, null, 6, 6, 1 },
                    { 10, new DateTime(2026, 9, 5, 0, 0, 0, 0, DateTimeKind.Utc), 4, new DateTime(2026, 9, 25, 0, 0, 0, 0, DateTimeKind.Utc), 8, 20, 3 },
                    { 11, new DateTime(2026, 2, 1, 0, 0, 0, 0, DateTimeKind.Utc), 5, new DateTime(2026, 2, 9, 0, 0, 0, 0, DateTimeKind.Utc), 7, 8, 3 },
                    { 12, new DateTime(2026, 5, 2, 0, 0, 0, 0, DateTimeKind.Utc), 6, null, 2, 5, 4 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "ClientId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "ClientId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "ClientId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "ClientId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "ItemId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "ItemId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "ItemId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "ItemId",
                keyValue: 10);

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
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "ClientId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "ClientId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "ClientId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "ClientId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "ClientId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Clients",
                keyColumn: "ClientId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "ItemId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "ItemId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "ItemId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "ItemId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "ItemId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Items",
                keyColumn: "ItemId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 8);
        }
    }
}
