using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FoodDelivery.Infrastructure.EfCore.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "food_delivery");

            migrationBuilder.CreateTable(
                name: "categories",
                schema: "food_delivery",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_categories", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "clients",
                schema: "food_delivery",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    full_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    phone = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    delivery_address = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_clients", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "restaurants",
                schema: "food_delivery",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    address = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    rating = table.Column<double>(type: "float", nullable: false),
                    working_hours = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_restaurants", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "dishes",
                schema: "food_delivery",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    title = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    weight = table.Column<int>(type: "int", nullable: false),
                    price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    category_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dishes", x => x.id);
                    table.ForeignKey(
                        name: "FK_dishes_categories_category_id",
                        column: x => x.category_id,
                        principalSchema: "food_delivery",
                        principalTable: "categories",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "orders",
                schema: "food_delivery",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    cooked_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    delivered_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    client_id = table.Column<int>(type: "int", nullable: false),
                    restaurant_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_orders", x => x.id);
                    table.ForeignKey(
                        name: "FK_orders_clients_client_id",
                        column: x => x.client_id,
                        principalSchema: "food_delivery",
                        principalTable: "clients",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_orders_restaurants_restaurant_id",
                        column: x => x.restaurant_id,
                        principalSchema: "food_delivery",
                        principalTable: "restaurants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "order_items",
                schema: "food_delivery",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    order_id = table.Column<int>(type: "int", nullable: false),
                    dish_id = table.Column<int>(type: "int", nullable: false),
                    quantity = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_order_items", x => x.id);
                    table.ForeignKey(
                        name: "FK_order_items_dishes_dish_id",
                        column: x => x.dish_id,
                        principalSchema: "food_delivery",
                        principalTable: "dishes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_order_items_orders_order_id",
                        column: x => x.order_id,
                        principalSchema: "food_delivery",
                        principalTable: "orders",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                schema: "food_delivery",
                table: "categories",
                columns: new[] { "id", "name" },
                values: new object[,]
                {
                    { 1, "Пицца" },
                    { 2, "Суши" },
                    { 3, "Бургеры" },
                    { 4, "Десерты" },
                    { 5, "Напитки" },
                    { 6, "Салаты" },
                    { 7, "Супы" },
                    { 8, "Выпечка" },
                    { 9, "Паста" },
                    { 10, "Шашлык" }
                });

            migrationBuilder.InsertData(
                schema: "food_delivery",
                table: "clients",
                columns: new[] { "id", "delivery_address", "full_name", "phone" },
                values: new object[,]
                {
                    { 1, "ул. Гагарина, 1", "Иванов Иван Иванович", "+79991112233" },
                    { 2, "ул. Полевая, 12", "Петрова Анна Сергеевна", "+79994445566" },
                    { 3, "ул. Лесная, 5", "Смирнов Дмитрий Александрович", "+79997778899" },
                    { 4, "ул. Чехова, 3", "Алексеева Ольга Игоревна", "+79992223344" },
                    { 5, "ул. Новая, 8", "Кузнецов Сергей Петрович", "+79995556677" },
                    { 6, "ул. Пушкина, 15", "Васильева Елена Николаевна", "+79998889900" },
                    { 7, "ул. Садовая, 2", "Попов Игорь Сергеевич", "+79993334455" },
                    { 8, "ул. Полевая, 21", "Морозова Наталья Юрьевна", "+79996667788" },
                    { 9, "ул. Лесная, 4", "Федоров Андрей Олегович", "+79999990011" },
                    { 10, "ул. Набережная, 30", "Соколов Денис Витальевич", "+79991239876" }
                });

            migrationBuilder.InsertData(
                schema: "food_delivery",
                table: "restaurants",
                columns: new[] { "id", "address", "name", "rating", "working_hours" },
                values: new object[,]
                {
                    { 1, "ул. Ленина, 5", "Додо Пицца", 4.7999999999999998, "10:00-23:00" },
                    { 2, "ул. Садовая, 12", "Тануки", 4.5, "11:00-23:00" },
                    { 3, "пр. Мира, 3", "Вкусно и точка", 4.2000000000000002, "06:00-00:00" },
                    { 4, "ул. Чехова, 8", "Шоколадница", 4.4000000000000004, "08:00-22:00" },
                    { 5, "ул. Новая, 1", "Папа Джонс", 4.5999999999999996, "10:00-23:00" },
                    { 6, "ул. Гагарина, 4", "Якитория", 4.2999999999999998, "11:00-23:00" },
                    { 7, "ул. Кирова, 17", "Бургер Кинг", 4.0999999999999996, "09:00-22:00" },
                    { 8, "ул. Полевая, 10", "Теремок", 4.4000000000000004, "10:00-21:00" },
                    { 9, "пр. Просвещения, 2", "Марчеллис", 4.7000000000000002, "12:00-23:00" },
                    { 10, "ул. Набережная, 15", "Мясо и Вино", 4.9000000000000004, "12:00-01:00" }
                });

            migrationBuilder.InsertData(
                schema: "food_delivery",
                table: "dishes",
                columns: new[] { "id", "category_id", "price", "title", "weight" },
                values: new object[,]
                {
                    { 1, 1, 700m, "Пепперони", 500 },
                    { 2, 1, 550m, "Маргарита", 450 },
                    { 3, 2, 450m, "Филадельфия", 220 },
                    { 4, 2, 400m, "Калифорния", 210 },
                    { 5, 3, 350m, "Чизбургер", 300 },
                    { 6, 3, 400m, "Воппер", 350 },
                    { 7, 4, 300m, "Чизкейк", 150 },
                    { 8, 4, 350m, "Тирамису", 130 },
                    { 9, 5, 150m, "Морс Клюквенный", 500 },
                    { 10, 5, 120m, "Кока-Кола", 500 },
                    { 11, 6, 420m, "Цезарь", 200 },
                    { 12, 7, 380m, "Борщ", 400 },
                    { 13, 8, 180m, "Круассан", 80 },
                    { 14, 9, 520m, "Карбонара", 350 },
                    { 15, 10, 650m, "Шашлык из свинины", 300 }
                });

            migrationBuilder.InsertData(
                schema: "food_delivery",
                table: "orders",
                columns: new[] { "id", "client_id", "cooked_at", "delivered_at", "restaurant_id" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2026, 10, 1, 12, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 10, 1, 12, 40, 0, 0, DateTimeKind.Unspecified), 1 },
                    { 2, 2, new DateTime(2026, 10, 1, 13, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 10, 1, 13, 35, 0, 0, DateTimeKind.Unspecified), 1 },
                    { 3, 3, new DateTime(2026, 10, 2, 18, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 10, 2, 18, 50, 0, 0, DateTimeKind.Unspecified), 1 },
                    { 4, 1, new DateTime(2026, 10, 2, 19, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 10, 2, 19, 25, 0, 0, DateTimeKind.Unspecified), 1 },
                    { 5, 4, new DateTime(2026, 10, 3, 12, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 10, 3, 13, 0, 0, 0, DateTimeKind.Unspecified), 2 },
                    { 6, 5, new DateTime(2026, 10, 3, 14, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 10, 3, 14, 45, 0, 0, DateTimeKind.Unspecified), 2 },
                    { 7, 4, new DateTime(2026, 10, 4, 13, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 10, 4, 13, 55, 0, 0, DateTimeKind.Unspecified), 2 },
                    { 8, 6, new DateTime(2026, 10, 4, 19, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 10, 4, 20, 10, 0, 0, DateTimeKind.Unspecified), 2 },
                    { 9, 7, new DateTime(2026, 10, 5, 20, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 10, 5, 20, 40, 0, 0, DateTimeKind.Unspecified), 2 },
                    { 10, 8, new DateTime(2026, 10, 1, 8, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 10, 1, 8, 20, 0, 0, DateTimeKind.Unspecified), 3 },
                    { 11, 9, new DateTime(2026, 10, 2, 9, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 10, 2, 9, 20, 0, 0, DateTimeKind.Unspecified), 3 },
                    { 12, 10, new DateTime(2026, 10, 5, 15, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 10, 5, 15, 30, 0, 0, DateTimeKind.Unspecified), 3 },
                    { 13, 2, new DateTime(2026, 10, 1, 16, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 10, 1, 16, 45, 0, 0, DateTimeKind.Unspecified), 4 },
                    { 14, 3, new DateTime(2026, 10, 4, 11, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 10, 4, 11, 35, 0, 0, DateTimeKind.Unspecified), 4 },
                    { 15, 1, new DateTime(2026, 10, 2, 21, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 10, 2, 21, 45, 0, 0, DateTimeKind.Unspecified), 5 },
                    { 16, 5, new DateTime(2026, 10, 6, 18, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 10, 6, 18, 55, 0, 0, DateTimeKind.Unspecified), 6 },
                    { 17, 6, new DateTime(2026, 10, 6, 19, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 10, 6, 19, 45, 0, 0, DateTimeKind.Unspecified), 6 },
                    { 18, 7, new DateTime(2026, 10, 7, 13, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 10, 7, 13, 35, 0, 0, DateTimeKind.Unspecified), 9 },
                    { 19, 8, new DateTime(2026, 10, 7, 14, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 10, 7, 14, 40, 0, 0, DateTimeKind.Unspecified), 9 },
                    { 20, 4, new DateTime(2026, 10, 8, 21, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 10, 8, 22, 10, 0, 0, DateTimeKind.Unspecified), 10 }
                });

            migrationBuilder.InsertData(
                schema: "food_delivery",
                table: "order_items",
                columns: new[] { "id", "dish_id", "order_id", "quantity" },
                values: new object[,]
                {
                    { 1, 1, 1, 2 },
                    { 2, 2, 2, 1 },
                    { 3, 1, 3, 3 },
                    { 4, 2, 4, 2 },
                    { 5, 3, 5, 4 },
                    { 6, 4, 6, 2 },
                    { 7, 3, 7, 6 },
                    { 8, 4, 8, 3 },
                    { 9, 3, 9, 2 },
                    { 10, 5, 10, 2 },
                    { 11, 6, 11, 2 },
                    { 12, 5, 12, 3 },
                    { 13, 7, 13, 2 },
                    { 14, 8, 14, 3 },
                    { 15, 1, 15, 2 },
                    { 16, 3, 16, 3 },
                    { 17, 9, 17, 4 },
                    { 18, 14, 18, 2 },
                    { 19, 14, 19, 3 },
                    { 20, 15, 20, 10 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_dishes_category_id",
                schema: "food_delivery",
                table: "dishes",
                column: "category_id");

            migrationBuilder.CreateIndex(
                name: "IX_order_items_dish_id",
                schema: "food_delivery",
                table: "order_items",
                column: "dish_id");

            migrationBuilder.CreateIndex(
                name: "IX_order_items_order_id",
                schema: "food_delivery",
                table: "order_items",
                column: "order_id");

            migrationBuilder.CreateIndex(
                name: "IX_orders_client_id",
                schema: "food_delivery",
                table: "orders",
                column: "client_id");

            migrationBuilder.CreateIndex(
                name: "IX_orders_restaurant_id",
                schema: "food_delivery",
                table: "orders",
                column: "restaurant_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "order_items",
                schema: "food_delivery");

            migrationBuilder.DropTable(
                name: "dishes",
                schema: "food_delivery");

            migrationBuilder.DropTable(
                name: "orders",
                schema: "food_delivery");

            migrationBuilder.DropTable(
                name: "categories",
                schema: "food_delivery");

            migrationBuilder.DropTable(
                name: "clients",
                schema: "food_delivery");

            migrationBuilder.DropTable(
                name: "restaurants",
                schema: "food_delivery");
        }
    }
}
