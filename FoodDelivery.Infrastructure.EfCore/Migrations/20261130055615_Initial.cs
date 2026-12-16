using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FoodDelivery.Infrastructure.EfCore.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "couriers",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    full_name = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false),
                    phone_number = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false),
                    transport = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_couriers", x => x.id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "customers",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    full_name = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false),
                    phone_number = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false),
                    address = table.Column<string>(type: "varchar(250)", maxLength: 250, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_customers", x => x.id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "dish_categories",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    name = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dish_categories", x => x.id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "restaurants",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    name = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false),
                    address = table.Column<string>(type: "varchar(250)", maxLength: 250, nullable: false),
                    rating = table.Column<double>(type: "double", nullable: true),
                    working_hours = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_restaurants", x => x.id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "dishes",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    name = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false),
                    weight = table.Column<int>(type: "int", nullable: false),
                    price = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    category_id = table.Column<int>(type: "int", nullable: false),
                    restaurant_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dishes", x => x.id);
                    table.ForeignKey(
                        name: "FK_dishes_dish_categories_category_id",
                        column: x => x.category_id,
                        principalTable: "dish_categories",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_dishes_restaurants_restaurant_id",
                        column: x => x.restaurant_id,
                        principalTable: "restaurants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "orders",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    created_at = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    delivered_at = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    delivery_address = table.Column<string>(type: "varchar(250)", maxLength: 250, nullable: false),
                    status = table.Column<int>(type: "int", nullable: false),
                    customer_id = table.Column<int>(type: "int", nullable: false),
                    restaurant_id = table.Column<int>(type: "int", nullable: false),
                    courier_id = table.Column<int>(type: "int", nullable: true),
                    payment_method = table.Column<int>(type: "int", nullable: false),
                    delivery_fee = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    total = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_orders", x => x.id);
                    table.ForeignKey(
                        name: "FK_orders_couriers_courier_id",
                        column: x => x.courier_id,
                        principalTable: "couriers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_orders_customers_customer_id",
                        column: x => x.customer_id,
                        principalTable: "customers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_orders_restaurants_restaurant_id",
                        column: x => x.restaurant_id,
                        principalTable: "restaurants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "order_items",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    quantity = table.Column<int>(type: "int", nullable: false),
                    unit_price = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    order_id = table.Column<int>(type: "int", nullable: false),
                    dish_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_order_items", x => x.id);
                    table.ForeignKey(
                        name: "FK_order_items_dishes_dish_id",
                        column: x => x.dish_id,
                        principalTable: "dishes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_order_items_orders_order_id",
                        column: x => x.order_id,
                        principalTable: "orders",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.InsertData(
                table: "couriers",
                columns: new[] { "id", "full_name", "phone_number", "transport" },
                values: new object[,]
                {
                    { 1, "Петров А.", "+79171000001", 1 },
                    { 2, "Петров Б.", "+79171000002", 3 },
                    { 3, "Петров В.", "+79171000003", 0 },
                    { 4, "Петров Г.", "+79171000004", 2 },
                    { 5, "Петров Д.", "+79171000005", 1 },
                    { 6, "Петров Е.", "+79171000006", 3 },
                    { 7, "Петров Ё.", "+79171000007", 2 },
                    { 8, "Петров Ж.", "+79171000008", 0 },
                    { 9, "Петров З.", "+79171000009", 1 },
                    { 10, "Петров И.", "+79171000010", 3 }
                });

            migrationBuilder.InsertData(
                table: "customers",
                columns: new[] { "id", "address", "full_name", "phone_number" },
                values: new object[,]
                {
                    { 1, "ул. Ленина 1", "Иванов А.", "+79170000001" },
                    { 2, "ул. Ленина 2", "Иванов Б.", "+79170000002" },
                    { 3, "ул. Ленина 3", "Иванов В.", "+79170000003" },
                    { 4, "ул. Ленина 4", "Иванов Г.", "+79170000004" },
                    { 5, "ул. Ленина 5", "Иванов Д.", "+79170000005" },
                    { 6, "ул. Ленина 6", "Иванов Е.", "+79170000006" },
                    { 7, "ул. Ленина 7", "Иванов Ё.", "+79170000007" },
                    { 8, "ул. Ленина 8", "Иванов Ж.", "+79170000008" },
                    { 9, "ул. Ленина 9", "Иванов З.", "+79170000009" },
                    { 10, "ул. Ленина 10", "Иванов И.", "+79170000010" }
                });

            migrationBuilder.InsertData(
                table: "dish_categories",
                columns: new[] { "id", "name" },
                values: new object[,]
                {
                    { 1, "Пицца" },
                    { 2, "Суши" },
                    { 3, "Бургеры" },
                    { 4, "Салаты" },
                    { 5, "Супы" },
                    { 6, "Паста" },
                    { 7, "Закуски" },
                    { 8, "Напитки" },
                    { 9, "Десерты" },
                    { 10, "Завтраки" }
                });

            migrationBuilder.InsertData(
                table: "restaurants",
                columns: new[] { "id", "address", "name", "rating", "working_hours" },
                values: new object[,]
                {
                    { 1, "ул. Мира 25", "Пиццерия Pizza Tower", 4.7999999999999998, "10:00 - 23:00" },
                    { 2, "ул. Мира 100", "Суши-бар DANGANRONPA", 4.9000000000000004, "11:00 - 00:00" },
                    { 3, "ул. Мира 3", "Бургерная Machine Party", 4.5999999999999996, "09:00 - 22:00" },
                    { 4, "ул. Мира 40", "Кафе YAPYAP", 4.5, "08:00 - 21:00" },
                    { 5, "ул. Мира 7", "Кофейня Leblanc", 4.9000000000000004, "08:00 - 22:00" },
                    { 6, "ул. Мира 2", "Бургерная REPO", 4.4000000000000004, "10:00 - 22:00" },
                    { 7, "ул. Мира 15", "Чайхана ZAVOD", 4.2999999999999998, "11:00 - 23:00" },
                    { 8, "ул. Мира 33", "Пиццерия Noita", 4.7000000000000002, "10:00 - 23:00" },
                    { 9, "ул. Мира 21", "Пельменная Ъ", 4.2000000000000002, "09:00 - 21:00" },
                    { 10, "ул. Мира 8", "Блинная Sandrock", 4.5, "08:00 - 20:00" }
                });

            migrationBuilder.InsertData(
                table: "dishes",
                columns: new[] { "id", "category_id", "name", "price", "restaurant_id", "weight" },
                values: new object[,]
                {
                    { 1, 1, "Маргарита", 450m, 1, 450 },
                    { 2, 1, "Пепперони", 550m, 1, 500 },
                    { 3, 1, "Карбонара", 420m, 1, 480 },
                    { 4, 2, "Филадельфия", 890m, 2, 280 },
                    { 5, 2, "Калифорния", 320m, 2, 250 },
                    { 6, 2, "Суши с лососем", 180m, 2, 70 },
                    { 7, 3, "Шефбургер", 350m, 3, 320 },
                    { 8, 3, "Чизбургер", 470m, 3, 290 },
                    { 9, 3, "Картофель фри", 150m, 3, 150 },
                    { 10, 4, "Цезарь", 320m, 4, 220 }
                });

            migrationBuilder.InsertData(
                table: "orders",
                columns: new[] { "id", "courier_id", "created_at", "customer_id", "delivered_at", "delivery_address", "delivery_fee", "payment_method", "restaurant_id", "status", "total" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2024, 5, 1, 12, 0, 0, 0, DateTimeKind.Unspecified), 1, new DateTime(2024, 5, 1, 12, 35, 0, 0, DateTimeKind.Unspecified), "ул. Ленина 1", 150m, 1, 1, 3, 1700m },
                    { 2, 2, new DateTime(2024, 5, 2, 18, 30, 0, 0, DateTimeKind.Unspecified), 2, new DateTime(2024, 5, 2, 18, 50, 0, 0, DateTimeKind.Unspecified), "ул. Ленина 2", 150m, 0, 1, 3, 700m },
                    { 3, 3, new DateTime(2024, 5, 3, 19, 0, 0, 0, DateTimeKind.Unspecified), 3, new DateTime(2024, 5, 3, 19, 45, 0, 0, DateTimeKind.Unspecified), "ул. Ленина 3", 200m, 2, 2, 3, 2300m },
                    { 4, 1, new DateTime(2024, 5, 5, 13, 15, 0, 0, DateTimeKind.Unspecified), 4, null, "ул. Ленина 4", 200m, 1, 2, 2, 1060m },
                    { 5, 4, new DateTime(2024, 5, 6, 20, 45, 0, 0, DateTimeKind.Unspecified), 5, null, "ул. Ленина 5", 100m, 0, 3, 1, 1270m },
                    { 6, 5, new DateTime(2024, 5, 8, 11, 0, 0, 0, DateTimeKind.Unspecified), 6, new DateTime(2024, 5, 8, 11, 40, 0, 0, DateTimeKind.Unspecified), "ул. Ленина 6", 120m, 2, 4, 3, 760m },
                    { 7, 6, new DateTime(2024, 5, 10, 14, 20, 0, 0, DateTimeKind.Unspecified), 7, null, "ул. Ленина 7", 90m, 1, 5, 4, 510m },
                    { 11, 10, new DateTime(2024, 5, 20, 12, 50, 0, 0, DateTimeKind.Unspecified), 1, new DateTime(2024, 5, 20, 13, 20, 0, 0, DateTimeKind.Unspecified), "ул. Ленина 1", 80m, 2, 1, 3, 500m },
                    { 12, 2, new DateTime(2024, 5, 22, 19, 30, 0, 0, DateTimeKind.Unspecified), 2, new DateTime(2024, 5, 22, 20, 5, 0, 0, DateTimeKind.Unspecified), "ул. Ленина 2", 110m, 0, 1, 3, 1010m },
                    { 13, 3, new DateTime(2024, 5, 24, 15, 0, 0, 0, DateTimeKind.Unspecified), 3, new DateTime(2024, 5, 24, 15, 30, 0, 0, DateTimeKind.Unspecified), "ул. Ленина 3", 250m, 1, 2, 3, 2390m },
                    { 14, 1, new DateTime(2024, 5, 25, 14, 0, 0, 0, DateTimeKind.Unspecified), 3, new DateTime(2024, 5, 25, 14, 30, 0, 0, DateTimeKind.Unspecified), "ул. Ленина 3", 190m, 2, 3, 3, 1240m },
                    { 15, 7, new DateTime(2024, 5, 26, 17, 0, 0, 0, DateTimeKind.Unspecified), 8, new DateTime(2024, 5, 26, 17, 35, 0, 0, DateTimeKind.Unspecified), "ул. Ленина 8", 130m, 0, 4, 3, 450m }
                });

            migrationBuilder.InsertData(
                table: "order_items",
                columns: new[] { "id", "dish_id", "order_id", "quantity", "unit_price" },
                values: new object[,]
                {
                    { 1, 1, 1, 1, 450m },
                    { 2, 2, 1, 2, 550m },
                    { 3, 2, 2, 1, 550m },
                    { 4, 4, 3, 2, 890m },
                    { 5, 5, 3, 1, 320m },
                    { 6, 5, 4, 1, 320m },
                    { 7, 6, 4, 3, 180m },
                    { 8, 7, 5, 2, 350m },
                    { 9, 8, 5, 1, 470m },
                    { 10, 10, 6, 2, 320m },
                    { 11, 3, 7, 1, 420m },
                    { 12, 3, 11, 1, 420m },
                    { 13, 1, 12, 2, 450m },
                    { 14, 4, 13, 2, 890m },
                    { 15, 6, 13, 2, 180m },
                    { 16, 7, 14, 3, 350m },
                    { 17, 10, 15, 1, 320m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_dishes_category_id",
                table: "dishes",
                column: "category_id");

            migrationBuilder.CreateIndex(
                name: "IX_dishes_restaurant_id",
                table: "dishes",
                column: "restaurant_id");

            migrationBuilder.CreateIndex(
                name: "IX_order_items_dish_id",
                table: "order_items",
                column: "dish_id");

            migrationBuilder.CreateIndex(
                name: "IX_order_items_order_id",
                table: "order_items",
                column: "order_id");

            migrationBuilder.CreateIndex(
                name: "IX_orders_courier_id",
                table: "orders",
                column: "courier_id");

            migrationBuilder.CreateIndex(
                name: "IX_orders_customer_id",
                table: "orders",
                column: "customer_id");

            migrationBuilder.CreateIndex(
                name: "IX_orders_restaurant_id",
                table: "orders",
                column: "restaurant_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "order_items");

            migrationBuilder.DropTable(
                name: "dishes");

            migrationBuilder.DropTable(
                name: "orders");

            migrationBuilder.DropTable(
                name: "dish_categories");

            migrationBuilder.DropTable(
                name: "couriers");

            migrationBuilder.DropTable(
                name: "customers");

            migrationBuilder.DropTable(
                name: "restaurants");
        }
    }
}
