using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FoodDelivery.Infrastructure.EntityFrameworkCore.Migrations
{
    /// <inheritdoc />
    public partial class InitialSeed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Couriers",
                columns: new[] { "Id", "FullName", "IsActive", "Phone", "Vehicle" },
                values: new object[,]
                {
                    { 1, "Максим Краснов", true, "+79991000001", "Lada Granta" },
                    { 2, "Алексей Смирнов", true, "+79991000002", "Велосипед" },
                    { 3, "Евгений Попов", true, "+79991000003", "Электросамокат" },
                    { 4, "Владимир Лебедев", true, "+79991000004", "Kia Rio" },
                    { 5, "Артем Козлов", true, "+79991000005", "Пешком" },
                    { 6, "Роман Новиков", true, "+79991000006", "Hyundai Solaris" },
                    { 7, "Денис Морозов", true, "+79991000007", "Велосипед" },
                    { 8, "Павел Соколов", true, "+79991000008", "Электросамокат" },
                    { 9, "Игорь Медведев", true, "+79991000009", "Пешком" },
                    { 10, "Александр Григорьев", true, "+79991000010", "Велосипед" }
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "Id", "DeliveryAddress", "Name", "Phone" },
                values: new object[,]
                {
                    { 1, "ул. Ленина, д. 10", "Вадим Владимиров", "+79990000000" },
                    { 2, "ул. Пушкина, д. 4", "Иван Лапшин", "+79991112233" },
                    { 3, "ул. Гагарина, д. 15", "Максим Громов", "+79992223344" },
                    { 4, "ул. Мира, д. 8", "Анна Иванова", "+79993334455" },
                    { 5, "ул. Советская, д. 22", "Иван Петров", "+79994445566" },
                    { 6, "ул. Кирова, д. 3", "Елена Сидорова", "+79995556677" },
                    { 7, "ул. Лесная, д. 11", "Дмитрий Волков", "+79996667788" },
                    { 8, "ул. Новая, д. 7", "Ольга Морозова", "+79997778899" },
                    { 9, "ул. Парковая, д. 5", "Сергей Васильев", "+79998889900" },
                    { 10, "ул. Полевая, д. 20", "Мария Смирнова", "+79999990011" }
                });

            migrationBuilder.InsertData(
                table: "DishCategories",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Фастфуд" },
                    { 2, "Основные блюда" },
                    { 3, "Напитки" },
                    { 4, "Пицца" },
                    { 5, "Суши и роллы" },
                    { 6, "Супы" },
                    { 7, "Салаты" },
                    { 8, "Десерты" },
                    { 9, "Завтраки" },
                    { 10, "Закуски" }
                });

            migrationBuilder.InsertData(
                table: "Restaurants",
                columns: new[] { "Id", "Address", "IsActive", "Name", "Rating", "WorkingHours" },
                values: new object[,]
                {
                    { 1, "ул. Полевая, д. 15", true, "Вкусно — и точка", 4.7000000000000002, "08:00 - 23:00" },
                    { 2, "ул. Молодогвардейская, д. 135", true, "Крошка картошка", 4.5, "09:00 - 22:00" },
                    { 3, "ул. Ново-Садовая, д. 8А", true, "Dodo Pizza", 4.7999999999999998, "10:00 - 00:00" },
                    { 4, "ул. Дыбенко, д. 30", true, "Бургер Кинг", 4.4000000000000004, "10:00 - 23:00" },
                    { 5, "ул. Авроры, д. 209", false, "Rostic's", 4.2000000000000002, "10:00 - 22:00" },
                    { 6, "Московское ш., д. 252", true, "Перчини", 4.9000000000000004, "12:00 - 00:00" },
                    { 7, "ул. 6-я просека, д. 149", true, "Суши Wok", 4.2999999999999998, "10:00 - 23:00" },
                    { 8, "ул. Георгия Димитрова, д. 110", true, "Папа Джонс", 4.5999999999999996, "10:00 - 23:00" },
                    { 9, "Московское ш., д. 205", true, "Старик Хинкалыч", 4.7999999999999998, "11:00 - 23:00" },
                    { 10, "ул. Дачная, д. 2", true, "Тануки", 4.7000000000000002, "11:00 - 01:00" }
                });

            migrationBuilder.InsertData(
                table: "Dishes",
                columns: new[] { "Id", "CategoryId", "Name", "Price", "RestaurantId", "Weight" },
                values: new object[,]
                {
                    { 1, 1, "Гранд", 190m, 1, 250 },
                    { 2, 1, "Картофель фри", 100m, 1, 100 },
                    { 3, 2, "Печень жареная с луком", 350m, 2, 300 },
                    { 4, 4, "Маргарита", 490m, 3, 450 },
                    { 5, 1, "Воппер", 250m, 4, 280 },
                    { 6, 2, "Блин с грибами", 220m, 6, 200 },
                    { 7, 5, "Филадельфия", 550m, 7, 270 },
                    { 8, 4, "Пепперони", 600m, 8, 500 },
                    { 9, 3, "Капучино", 180m, 9, 300 },
                    { 10, 2, "Удон с курицей", 420m, 10, 350 }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "Id", "Comment", "CourierId", "CustomerId", "DeliveryAddress", "DeliveryTime", "OrderTime", "PaymentMethod", "RestaurantId", "Status", "TotalAmount" },
                values: new object[,]
                {
                    { 1, null, 1, 2, "ул. Пушкина, д. 4", new DateTime(2026, 5, 10, 12, 40, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 5, 10, 12, 0, 0, 0, DateTimeKind.Unspecified), 2, 1, 3, 1500m },
                    { 2, null, 1, 3, "ул. Гагарина, д. 15", new DateTime(2026, 5, 10, 13, 30, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 5, 10, 13, 0, 0, 0, DateTimeKind.Unspecified), 1, 1, 2, 800m },
                    { 3, null, 1, 4, "ул. Мира, д. 8", new DateTime(2026, 5, 11, 14, 45, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 5, 11, 14, 0, 0, 0, DateTimeKind.Unspecified), 2, 1, 3, 2500m },
                    { 4, null, 2, 5, "ул. Советская, д. 22", new DateTime(2026, 5, 11, 15, 35, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 5, 11, 15, 0, 0, 0, DateTimeKind.Unspecified), 0, 2, 2, 3000m },
                    { 5, null, 3, 5, "ул. Советская, д. 22", new DateTime(2026, 5, 12, 10, 30, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 5, 12, 10, 0, 0, 0, DateTimeKind.Unspecified), 2, 3, 3, 1200m },
                    { 6, null, 4, 6, "ул. Кирова, д. 3", new DateTime(2026, 5, 12, 11, 50, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 5, 12, 11, 0, 0, 0, DateTimeKind.Unspecified), 1, 4, 4, 500m },
                    { 7, null, 2, 7, "ул. Лесная, д. 11", new DateTime(2026, 5, 13, 16, 30, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 5, 13, 16, 0, 0, 0, DateTimeKind.Unspecified), 2, 2, 2, 1800m },
                    { 8, null, 5, 8, "ул. Новая, д. 7", new DateTime(2026, 5, 14, 17, 40, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 5, 14, 17, 0, 0, 0, DateTimeKind.Unspecified), 0, 6, 3, 900m },
                    { 9, null, 2, 9, "ул. Парковая, д. 5", new DateTime(2026, 5, 15, 18, 25, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 5, 15, 18, 0, 0, 0, DateTimeKind.Unspecified), 2, 2, 2, 2100m },
                    { 10, null, 6, 10, "ул. Полевая, д. 20", new DateTime(2026, 5, 16, 19, 45, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 5, 16, 19, 0, 0, 0, DateTimeKind.Unspecified), 2, 10, 3, 3500m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Couriers",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Couriers",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Couriers",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Couriers",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "DishCategories",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "DishCategories",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "DishCategories",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "DishCategories",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "DishCategories",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Dishes",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Dishes",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Dishes",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Dishes",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Dishes",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Dishes",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Dishes",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Dishes",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Dishes",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Dishes",
                keyColumn: "Id",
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
                table: "Restaurants",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Couriers",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Couriers",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Couriers",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Couriers",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Couriers",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Couriers",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "DishCategories",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "DishCategories",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "DishCategories",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "DishCategories",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "DishCategories",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Restaurants",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Restaurants",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Restaurants",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Restaurants",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Restaurants",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Restaurants",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Restaurants",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Restaurants",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Restaurants",
                keyColumn: "Id",
                keyValue: 10);
        }
    }
}
