using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EnterpriseDevelopment.Infrastructure.EFCore.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Clients",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:IdentitySequenceOptions", "'100', '1', '', '', 'False', '1'")
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    FullName = table.Column<string>(type: "text", nullable: false),
                    PhoneNumber = table.Column<string>(type: "text", nullable: false),
                    DeliveryAddress = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Clients", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DishCategories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:IdentitySequenceOptions", "'100', '1', '', '', 'False', '1'")
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DishCategories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Restaurants",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:IdentitySequenceOptions", "'100', '1', '', '', 'False', '1'")
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Address = table.Column<string>(type: "text", nullable: false),
                    Rating = table.Column<double>(type: "double precision", nullable: false),
                    OpeningTime = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                    ClosingTime = table.Column<TimeOnly>(type: "time without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Restaurants", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Dishes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:IdentitySequenceOptions", "'100', '1', '', '', 'False', '1'")
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Weight = table.Column<int>(type: "integer", nullable: false),
                    Price = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    CategoryId = table.Column<int>(type: "integer", nullable: false),
                    RestaurantId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Dishes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Dishes_DishCategories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "DishCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Dishes_Restaurants_RestaurantId",
                        column: x => x.RestaurantId,
                        principalTable: "Restaurants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:IdentitySequenceOptions", "'100', '1', '', '', 'False', '1'")
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ClientId = table.Column<int>(type: "integer", nullable: false),
                    RestaurantId = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    DeliveredAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Orders_Clients_ClientId",
                        column: x => x.ClientId,
                        principalTable: "Clients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Orders_Restaurants_RestaurantId",
                        column: x => x.RestaurantId,
                        principalTable: "Restaurants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OrderItems",
                columns: table => new
                {
                    OrderId = table.Column<int>(type: "integer", nullable: false),
                    DishId = table.Column<int>(type: "integer", nullable: false),
                    Quantity = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderItems", x => new { x.OrderId, x.DishId });
                    table.ForeignKey(
                        name: "FK_OrderItems_Dishes_DishId",
                        column: x => x.DishId,
                        principalTable: "Dishes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderItems_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Clients",
                columns: new[] { "Id", "DeliveryAddress", "FullName", "PhoneNumber" },
                values: new object[,]
                {
                    { 1, "ул. Гагарина, 10", "Иванов Иван Иванович", "+79991234501" },
                    { 2, "ул. Московская, 25", "Петров Пётр Сергеевич", "+79991234502" },
                    { 3, "ул. Победы, 15", "Сидорова Анна Андреевна", "+79991234503" },
                    { 4, "ул. Ленинградская, 40", "Кузнецов Алексей Олегович", "+79991234504" },
                    { 5, "ул. Советской Армии, 30", "Смирнова Екатерина Павловна", "+79991234505" },
                    { 6, "ул. Самарская, 81", "Попов Дмитрий Игоревич", "+79991234506" },
                    { 7, "ул. Осипенко, 12", "Соколова Мария Олеговна", "+79991234507" },
                    { 8, "ул. Полевая, 55", "Морозов Артём Сергеевич", "+79991234508" },
                    { 9, "ул. Авроры, 100", "Волкова Алина Романовна", "+79991234509" },
                    { 10, "Московское шоссе, 20", "Орлов Максим Евгеньевич", "+79991234510" }
                });

            migrationBuilder.InsertData(
                table: "DishCategories",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Пицца" },
                    { 2, "Суши" },
                    { 3, "Бургеры" },
                    { 4, "Супы" },
                    { 5, "Салаты" },
                    { 6, "Десерты" },
                    { 7, "Напитки" },
                    { 8, "Закуски" },
                    { 9, "Паста" },
                    { 10, "Горячие блюда" }
                });

            migrationBuilder.InsertData(
                table: "Restaurants",
                columns: new[] { "Id", "Address", "ClosingTime", "Name", "OpeningTime", "Rating" },
                values: new object[,]
                {
                    { 1, "ул. Гагарина, 10", new TimeOnly(23, 0, 0), "Сицилия", new TimeOnly(10, 0, 0), 4.7000000000000002 },
                    { 2, "ул. Московская, 25", new TimeOnly(23, 30, 0), "Токио", new TimeOnly(11, 0, 0), 4.5999999999999996 },
                    { 3, "ул. Победы, 15", new TimeOnly(22, 0, 0), "Burger House", new TimeOnly(9, 0, 0), 4.4000000000000004 },
                    { 4, "ул. Ленинградская, 40", new TimeOnly(23, 0, 0), "Хачапури", new TimeOnly(10, 0, 0), 4.7999999999999998 },
                    { 5, "ул. Советской Армии, 30", new TimeOnly(21, 0, 0), "Вилка", new TimeOnly(8, 0, 0), 4.2999999999999998 },
                    { 6, "ул. Самарская, 81", new TimeOnly(23, 0, 0), "Паста Бар", new TimeOnly(11, 0, 0), 4.5 },
                    { 7, "ул. Победы, 90", new TimeOnly(22, 0, 0), "Шашлык №1", new TimeOnly(10, 0, 0), 4.2000000000000002 },
                    { 8, "ул. Осипенко, 12", new TimeOnly(21, 0, 0), "Green Food", new TimeOnly(9, 0, 0), 4.5999999999999996 },
                    { 9, "ул. Полевая, 55", new TimeOnly(22, 0, 0), "Sweet Home", new TimeOnly(9, 0, 0), 4.9000000000000004 },
                    { 10, "ул. Авроры, 100", new TimeOnly(23, 0, 0), "Горячий двор", new TimeOnly(10, 0, 0), 4.0999999999999996 }
                });

            migrationBuilder.InsertData(
                table: "Dishes",
                columns: new[] { "Id", "CategoryId", "Name", "Price", "RestaurantId", "Weight" },
                values: new object[,]
                {
                    { 1, 1, "Пепперони", 520m, 1, 450 },
                    { 2, 1, "Маргарита", 450m, 1, 420 },
                    { 3, 2, "Филадельфия", 650m, 2, 260 },
                    { 4, 2, "Калифорния", 590m, 2, 240 },
                    { 5, 3, "Чизбургер", 390m, 3, 320 },
                    { 6, 10, "Хачапури по-аджарски", 480m, 4, 400 },
                    { 7, 4, "Борщ", 300m, 5, 350 },
                    { 8, 9, "Карбонара", 510m, 6, 330 },
                    { 9, 10, "Шашлык из свинины", 560m, 7, 300 },
                    { 10, 5, "Цезарь", 420m, 8, 250 },
                    { 11, 6, "Чизкейк", 350m, 9, 180 },
                    { 12, 7, "Лимонад", 230m, 10, 500 }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "Id", "ClientId", "CreatedAt", "DeliveredAt", "RestaurantId" },
                values: new object[,]
                {
                    { 1, 1, new DateTimeOffset(new DateTime(2026, 9, 1, 12, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new DateTimeOffset(new DateTime(2026, 9, 1, 12, 30, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1 },
                    { 2, 2, new DateTimeOffset(new DateTime(2026, 9, 2, 13, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new DateTimeOffset(new DateTime(2026, 9, 2, 13, 25, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1 },
                    { 3, 3, new DateTimeOffset(new DateTime(2026, 9, 3, 18, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new DateTimeOffset(new DateTime(2026, 9, 3, 18, 20, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1 },
                    { 4, 1, new DateTimeOffset(new DateTime(2026, 9, 4, 19, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new DateTimeOffset(new DateTime(2026, 9, 4, 19, 20, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 1 },
                    { 5, 4, new DateTimeOffset(new DateTime(2026, 9, 5, 12, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new DateTimeOffset(new DateTime(2026, 9, 5, 12, 40, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 2 },
                    { 6, 5, new DateTimeOffset(new DateTime(2026, 9, 6, 14, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new DateTimeOffset(new DateTime(2026, 9, 6, 14, 35, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 2 },
                    { 7, 1, new DateTimeOffset(new DateTime(2026, 9, 7, 18, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new DateTimeOffset(new DateTime(2026, 9, 7, 18, 45, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 2 },
                    { 8, 6, new DateTimeOffset(new DateTime(2026, 9, 8, 16, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new DateTimeOffset(new DateTime(2026, 9, 8, 16, 15, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 3 },
                    { 9, 7, new DateTimeOffset(new DateTime(2026, 9, 9, 16, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new DateTimeOffset(new DateTime(2026, 9, 9, 16, 30, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 3 },
                    { 10, 1, new DateTimeOffset(new DateTime(2026, 9, 10, 16, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new DateTimeOffset(new DateTime(2026, 9, 10, 16, 15, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 3 },
                    { 11, 8, new DateTimeOffset(new DateTime(2026, 9, 11, 12, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new DateTimeOffset(new DateTime(2026, 9, 11, 12, 25, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 4 },
                    { 12, 9, new DateTimeOffset(new DateTime(2026, 9, 12, 13, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new DateTimeOffset(new DateTime(2026, 9, 12, 13, 40, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), 5 }
                });

            migrationBuilder.InsertData(
                table: "OrderItems",
                columns: new[] { "DishId", "OrderId", "Quantity" },
                values: new object[,]
                {
                    { 1, 1, 1 },
                    { 2, 1, 1 },
                    { 2, 2, 2 },
                    { 1, 3, 2 },
                    { 2, 3, 1 },
                    { 1, 4, 1 },
                    { 2, 4, 2 },
                    { 3, 5, 1 },
                    { 4, 5, 1 },
                    { 3, 6, 2 },
                    { 3, 7, 1 },
                    { 4, 7, 2 },
                    { 5, 8, 2 },
                    { 5, 9, 1 },
                    { 5, 10, 3 },
                    { 6, 11, 2 },
                    { 7, 12, 2 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Dishes_CategoryId",
                table: "Dishes",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Dishes_RestaurantId",
                table: "Dishes",
                column: "RestaurantId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderItems_DishId",
                table: "OrderItems",
                column: "DishId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_ClientId",
                table: "Orders",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_RestaurantId",
                table: "Orders",
                column: "RestaurantId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OrderItems");

            migrationBuilder.DropTable(
                name: "Dishes");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "DishCategories");

            migrationBuilder.DropTable(
                name: "Clients");

            migrationBuilder.DropTable(
                name: "Restaurants");
        }
    }
}
