using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FoodDelivery.Infrastructure.EFCore.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "clients",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    full_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    phone = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    delivery_address = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_clients", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "dish_categories",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_dish_categories", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "restaurants",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    address = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    rating = table.Column<double>(type: "double precision", nullable: false),
                    open_time = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                    close_time = table.Column<TimeOnly>(type: "time without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_restaurants", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "dishes",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    weight = table.Column<int>(type: "integer", nullable: false),
                    price = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false),
                    category_id = table.Column<int>(type: "integer", nullable: false),
                    restaurant_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_dishes", x => x.id);
                    table.ForeignKey(
                        name: "fk_dishes_categories_category_id",
                        column: x => x.category_id,
                        principalTable: "dish_categories",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_dishes_restaurants_restaurant_id",
                        column: x => x.restaurant_id,
                        principalTable: "restaurants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "orders",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    client_id = table.Column<int>(type: "integer", nullable: false),
                    restaurant_id = table.Column<int>(type: "integer", nullable: false),
                    order_date_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    delivery_date_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    total_price = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_orders", x => x.id);
                    table.ForeignKey(
                        name: "fk_orders_clients_client_id",
                        column: x => x.client_id,
                        principalTable: "clients",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_orders_restaurants_restaurant_id",
                        column: x => x.restaurant_id,
                        principalTable: "restaurants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "order_dishes",
                columns: table => new
                {
                    order_id = table.Column<int>(type: "integer", nullable: false),
                    dish_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_order_dishes", x => new { x.order_id, x.dish_id });
                    table.ForeignKey(
                        name: "fk_order_dishes_dishes_dish_id",
                        column: x => x.dish_id,
                        principalTable: "dishes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_order_dishes_orders_order_id",
                        column: x => x.order_id,
                        principalTable: "orders",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "clients",
                columns: new[] { "id", "delivery_address", "full_name", "phone" },
                values: new object[,]
                {
                    { 1, "г. Самара, ул. Ленина, д. 10", "Зубенко Михаил Петрович", "+79277777777" },
                    { 2, "г. Самара, ул. Гагарина, д. 15", "Дылда Ольга Олеговна", "+79270001111" },
                    { 3, "г. Самара, ул. Гаражная, д. 21", "Заболотный Антон Иванович", "+79273333333" },
                    { 4, "г. Самара, ул. Гая, д. 8", "Скорлупа Иннокентий Сергеевич", "+79270101010" },
                    { 5, "г. Самара, ул. Революционная, д. 32", "Иванов Иван Иванович", "+79270202020" },
                    { 6, "г. Самара, ул. Ново-Садовая, д. 14", "Петушков Илья Викторович", "+7270000001" },
                    { 7, "г. Самара, ул. Стара-Загора, д. 5", "Костыль Ирина Петровна", "+79371004554" },
                    { 8, "г. Самара, ул. Дыбенко, д. 19", "Петров Петр Петрович", "+7271232323" },
                    { 9, "г. Самара, ул. Гаражная, д. 27", "Плотников Иван Иванович", "+79276547656" },
                    { 10, "г. Самара, ул. Мяги, д. 11", "Колодин Алексей Сергеевич", "+7271044141" }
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
                    { 6, "Горячие блюда" },
                    { 7, "Десерты" },
                    { 8, "Напитки" },
                    { 9, "Закуски" },
                    { 10, "Соусы" }
                });

            migrationBuilder.InsertData(
                table: "restaurants",
                columns: new[] { "id", "address", "close_time", "name", "open_time", "rating" },
                values: new object[,]
                {
                    { 1, "г. Самара, ул. Аэродромная, д. 25", new TimeOnly(23, 0, 0), "Ростикс", new TimeOnly(9, 0, 0), 4.7999999999999998 },
                    { 2, "г. Самара, ул. Дыбенко, д. 30", new TimeOnly(23, 0, 0), "Вкусно и точка", new TimeOnly(8, 0, 0), 4.5 },
                    { 3, "г. Самара, ул. Гагарина, д. 42", new TimeOnly(23, 0, 0), "Фуджи", new TimeOnly(10, 0, 0), 4.5999999999999996 },
                    { 4, "г. Самара, ул. Стара-Загора, д. 35", new TimeOnly(23, 0, 0), "Тануки", new TimeOnly(11, 0, 0), 4.7999999999999998 },
                    { 5, "г. Самара, ул. Дыбенко, д. 12", new TimeOnly(23, 15, 0), "Комитет", new TimeOnly(10, 0, 0), 4.9000000000000004 },
                    { 6, "г. Самара, ул. Революционная, д. 51", new TimeOnly(22, 30, 0), "Шашлычная", new TimeOnly(9, 0, 0), 4.2999999999999998 },
                    { 7, "г. Самара, ул. Ново-Садовая, д. 76", new TimeOnly(22, 0, 0), "Перчини", new TimeOnly(8, 30, 0), 4.5999999999999996 },
                    { 8, "г. Самара, ул. Пушкина, д. 14", new TimeOnly(23, 0, 0), "Дом Нино", new TimeOnly(11, 0, 0), 4.9000000000000004 },
                    { 9, "г. Самара, ул. Мяги, д. 28", new TimeOnly(23, 0, 0), "Супра", new TimeOnly(10, 0, 0), 4.9000000000000004 },
                    { 10, "г. Самара, ул. Куйбышева, д. 10", new TimeOnly(18, 0, 0), "Кафе Чаша", new TimeOnly(8, 0, 0), 4.5 }
                });

            migrationBuilder.InsertData(
                table: "dishes",
                columns: new[] { "id", "category_id", "name", "price", "restaurant_id", "weight" },
                values: new object[,]
                {
                    { 1, 1, "Пицца Маргарита", 550m, 1, 450 },
                    { 2, 3, "Чикенбургер", 420m, 1, 300 },
                    { 3, 3, "Бургер классический", 390m, 2, 320 },
                    { 4, 9, "Картофель фри", 190m, 2, 180 },
                    { 5, 2, "Филадельфия", 650m, 3, 280 },
                    { 6, 2, "Калифорния", 590m, 3, 260 },
                    { 7, 5, "Том Ям", 720m, 4, 400 },
                    { 8, 6, "Лапша с курицей", 540m, 4, 350 },
                    { 9, 6, "Стейк из говядины", 1250m, 5, 350 },
                    { 10, 4, "Салат Цезарь", 490m, 5, 250 },
                    { 11, 6, "Шашлык из свинины", 850m, 6, 400 },
                    { 12, 6, "Паста Карбонара", 620m, 7, 350 },
                    { 13, 7, "Тирамису", 390m, 8, 180 },
                    { 14, 6, "Хачапури", 580m, 9, 400 },
                    { 15, 5, "Борщ", 360m, 10, 350 }
                });

            migrationBuilder.InsertData(
                table: "orders",
                columns: new[] { "id", "client_id", "delivery_date_time", "order_date_time", "restaurant_id", "total_price" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2026, 9, 1, 12, 45, 0, 0, DateTimeKind.Utc), new DateTime(2026, 9, 1, 12, 10, 0, 0, DateTimeKind.Utc), 1, 970m },
                    { 2, 2, new DateTime(2026, 9, 1, 13, 55, 0, 0, DateTimeKind.Utc), new DateTime(2026, 9, 1, 13, 20, 0, 0, DateTimeKind.Utc), 2, 580m },
                    { 3, 3, new DateTime(2026, 9, 1, 14, 40, 0, 0, DateTimeKind.Utc), new DateTime(2026, 9, 1, 14, 0, 0, 0, DateTimeKind.Utc), 3, 650m },
                    { 4, 4, new DateTime(2026, 9, 1, 15, 50, 0, 0, DateTimeKind.Utc), new DateTime(2026, 9, 1, 15, 15, 0, 0, DateTimeKind.Utc), 4, 1260m },
                    { 5, 5, new DateTime(2026, 9, 2, 13, 20, 0, 0, DateTimeKind.Utc), new DateTime(2026, 9, 2, 12, 30, 0, 0, DateTimeKind.Utc), 5, 1740m },
                    { 6, 6, new DateTime(2026, 9, 2, 13, 45, 0, 0, DateTimeKind.Utc), new DateTime(2026, 9, 2, 13, 0, 0, 0, DateTimeKind.Utc), 6, 850m },
                    { 7, 7, new DateTime(2026, 9, 2, 14, 50, 0, 0, DateTimeKind.Utc), new DateTime(2026, 9, 2, 14, 10, 0, 0, DateTimeKind.Utc), 7, 620m },
                    { 8, 8, new DateTime(2026, 9, 2, 15, 35, 0, 0, DateTimeKind.Utc), new DateTime(2026, 9, 2, 15, 0, 0, 0, DateTimeKind.Utc), 8, 390m },
                    { 9, 9, new DateTime(2026, 9, 3, 12, 10, 0, 0, DateTimeKind.Utc), new DateTime(2026, 9, 3, 11, 30, 0, 0, DateTimeKind.Utc), 9, 580m },
                    { 10, 10, new DateTime(2026, 9, 3, 12, 30, 0, 0, DateTimeKind.Utc), new DateTime(2026, 9, 3, 12, 0, 0, 0, DateTimeKind.Utc), 10, 360m },
                    { 11, 1, new DateTime(2026, 9, 3, 13, 25, 0, 0, DateTimeKind.Utc), new DateTime(2026, 9, 3, 13, 0, 0, 0, DateTimeKind.Utc), 1, 550m },
                    { 12, 2, new DateTime(2026, 9, 3, 14, 30, 0, 0, DateTimeKind.Utc), new DateTime(2026, 9, 3, 14, 0, 0, 0, DateTimeKind.Utc), 2, 390m },
                    { 13, 3, new DateTime(2026, 9, 4, 12, 50, 0, 0, DateTimeKind.Utc), new DateTime(2026, 9, 4, 12, 15, 0, 0, DateTimeKind.Utc), 3, 1240m },
                    { 14, 4, new DateTime(2026, 9, 4, 14, 20, 0, 0, DateTimeKind.Utc), new DateTime(2026, 9, 4, 13, 30, 0, 0, DateTimeKind.Utc), 4, 720m },
                    { 15, 5, new DateTime(2026, 9, 4, 15, 45, 0, 0, DateTimeKind.Utc), new DateTime(2026, 9, 4, 15, 0, 0, 0, DateTimeKind.Utc), 5, 1250m },
                    { 16, 6, new DateTime(2026, 9, 5, 13, 5, 0, 0, DateTimeKind.Utc), new DateTime(2026, 9, 5, 12, 30, 0, 0, DateTimeKind.Utc), 1, 970m },
                    { 17, 7, new DateTime(2026, 9, 5, 13, 50, 0, 0, DateTimeKind.Utc), new DateTime(2026, 9, 5, 13, 15, 0, 0, DateTimeKind.Utc), 2, 580m }
                });

            migrationBuilder.InsertData(
                table: "order_dishes",
                columns: new[] { "dish_id", "order_id" },
                values: new object[,]
                {
                    { 1, 1 },
                    { 2, 1 },
                    { 3, 2 },
                    { 4, 2 },
                    { 5, 3 },
                    { 7, 4 },
                    { 8, 4 },
                    { 9, 5 },
                    { 10, 5 },
                    { 11, 6 },
                    { 12, 7 },
                    { 13, 8 },
                    { 14, 9 },
                    { 15, 10 },
                    { 1, 11 },
                    { 3, 12 },
                    { 5, 13 },
                    { 6, 13 },
                    { 7, 14 },
                    { 9, 15 },
                    { 1, 16 },
                    { 2, 16 },
                    { 3, 17 },
                    { 4, 17 }
                });

            migrationBuilder.CreateIndex(
                name: "ix_dishes_category_id",
                table: "dishes",
                column: "category_id");

            migrationBuilder.CreateIndex(
                name: "ix_dishes_restaurant_id",
                table: "dishes",
                column: "restaurant_id");

            migrationBuilder.CreateIndex(
                name: "ix_order_dishes_dish_id",
                table: "order_dishes",
                column: "dish_id");

            migrationBuilder.CreateIndex(
                name: "ix_orders_client_id",
                table: "orders",
                column: "client_id");

            migrationBuilder.CreateIndex(
                name: "ix_orders_restaurant_id",
                table: "orders",
                column: "restaurant_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "order_dishes");

            migrationBuilder.DropTable(
                name: "dishes");

            migrationBuilder.DropTable(
                name: "orders");

            migrationBuilder.DropTable(
                name: "dish_categories");

            migrationBuilder.DropTable(
                name: "clients");

            migrationBuilder.DropTable(
                name: "restaurants");
        }
    }
}
