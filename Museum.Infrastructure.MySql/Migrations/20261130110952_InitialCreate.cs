using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Museum.Infrastructure.MySql.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "exhibitions",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    name = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    theme = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    hall_number = table.Column<int>(type: "int", nullable: false),
                    start_date = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    end_date = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_exhibitions", x => x.id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "tours",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    date = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    start_time = table.Column<TimeSpan>(type: "time(6)", nullable: false),
                    duration_minutes = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_tours", x => x.id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "visitors",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    full_name = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    phone = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    birth_date = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_visitors", x => x.id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "tour_exhibitions",
                columns: table => new
                {
                    tour_id = table.Column<int>(type: "int", nullable: false),
                    exhibition_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_tour_exhibitions", x => new { x.tour_id, x.exhibition_id });
                    table.ForeignKey(
                        name: "fk_tour_exhibitions_exhibitions_exhibition_id",
                        column: x => x.exhibition_id,
                        principalTable: "exhibitions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_tour_exhibitions_tours_tour_id",
                        column: x => x.tour_id,
                        principalTable: "tours",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "tickets",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    tour_id = table.Column<int>(type: "int", nullable: false),
                    visitor_id = table.Column<int>(type: "int", nullable: false),
                    type = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    price = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_tickets", x => x.id);
                    table.ForeignKey(
                        name: "fk_tickets_tours_tour_id",
                        column: x => x.tour_id,
                        principalTable: "tours",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_tickets_visitors_visitor_id",
                        column: x => x.visitor_id,
                        principalTable: "visitors",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.InsertData(
                table: "exhibitions",
                columns: new[] { "id", "end_date", "hall_number", "name", "start_date", "theme" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 3, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "Барокко", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Art" },
                    { 2, new DateTime(2025, 4, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "Древний Египет", new DateTime(2025, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "History" },
                    { 3, new DateTime(2025, 5, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, "Космос", new DateTime(2025, 3, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Science" },
                    { 4, new DateTime(2025, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, "Дикая природа", new DateTime(2025, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nature" },
                    { 5, new DateTime(2025, 6, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, "Художники", new DateTime(2025, 4, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Art" },
                    { 6, new DateTime(2025, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "18 век", new DateTime(2025, 5, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "History" },
                    { 7, new DateTime(2025, 8, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "Средневековье", new DateTime(2025, 6, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "History" },
                    { 8, new DateTime(2025, 4, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, "Океаны", new DateTime(2025, 2, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nature" },
                    { 9, new DateTime(2025, 5, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, "Артефакты", new DateTime(2025, 3, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "History" },
                    { 10, new DateTime(2025, 9, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, "Древняя Греция", new DateTime(2025, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "History" },
                    { 11, new DateTime(2025, 10, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "Динозавры", new DateTime(2025, 8, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Science" }
                });

            migrationBuilder.InsertData(
                table: "tours",
                columns: new[] { "id", "date", "duration_minutes", "start_time" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 2, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 90, new TimeSpan(0, 10, 0, 0, 0) },
                    { 2, new DateTime(2025, 2, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 60, new TimeSpan(0, 14, 0, 0, 0) },
                    { 3, new DateTime(2025, 3, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 120, new TimeSpan(0, 11, 0, 0, 0) },
                    { 4, new DateTime(2025, 3, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 90, new TimeSpan(0, 15, 0, 0, 0) },
                    { 5, new DateTime(2025, 4, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 60, new TimeSpan(0, 10, 0, 0, 0) },
                    { 6, new DateTime(2025, 4, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 90, new TimeSpan(0, 13, 0, 0, 0) },
                    { 7, new DateTime(2025, 5, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 60, new TimeSpan(0, 11, 0, 0, 0) },
                    { 8, new DateTime(2025, 5, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), 120, new TimeSpan(0, 14, 0, 0, 0) },
                    { 9, new DateTime(2025, 6, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 90, new TimeSpan(0, 10, 0, 0, 0) },
                    { 10, new DateTime(2025, 6, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 60, new TimeSpan(0, 15, 0, 0, 0) },
                    { 11, new DateTime(2025, 7, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 90, new TimeSpan(0, 11, 0, 0, 0) }
                });

            migrationBuilder.InsertData(
                table: "visitors",
                columns: new[] { "id", "birth_date", "full_name", "phone" },
                values: new object[,]
                {
                    { 1, new DateTime(1990, 5, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Иванов Иван Иванович", "+79001234567" },
                    { 2, new DateTime(1985, 3, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Петрова Мария Сергеевна", "+79007654321" },
                    { 3, new DateTime(2000, 7, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Сидоров Алексей Петрович", "+79009876543" },
                    { 4, new DateTime(1978, 11, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Козлова Анна Дмитриевна", "+79001112233" },
                    { 5, new DateTime(1995, 1, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "Новиков Дмитрий Александрович", "+79004445566" },
                    { 6, new DateTime(1988, 6, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Морозова Елена Владимировна", "+79007778899" },
                    { 7, new DateTime(2003, 9, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "Волков Сергей Николаевич", "+79002223344" },
                    { 8, new DateTime(1975, 4, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Соколова Ольга Игоревна", "+79005556677" },
                    { 9, new DateTime(1992, 12, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "Баранова Вероника Алексеевна", "+79008889900" },
                    { 10, new DateTime(1983, 2, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "Степанова София Вячеславовна", "+79003334455" },
                    { 11, new DateTime(1998, 8, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Астафьев Вадим Батькович", "+79006667788" }
                });

            migrationBuilder.InsertData(
                table: "tickets",
                columns: new[] { "id", "price", "tour_id", "type", "visitor_id" },
                values: new object[,]
                {
                    { 1, 500m, 1, "Adult", 1 },
                    { 2, 250m, 1, "Concession", 2 },
                    { 3, 500m, 2, "Adult", 3 },
                    { 4, 250m, 2, "Concession", 4 },
                    { 5, 600m, 3, "Adult", 5 },
                    { 6, 500m, 4, "Adult", 6 },
                    { 7, 300m, 5, "Concession", 7 },
                    { 8, 500m, 6, "Adult", 8 },
                    { 9, 600m, 7, "Adult", 9 },
                    { 10, 250m, 8, "Concession", 10 },
                    { 11, 500m, 9, "Adult", 11 },
                    { 12, 300m, 10, "Concession", 1 }
                });

            migrationBuilder.InsertData(
                table: "tour_exhibitions",
                columns: new[] { "exhibition_id", "tour_id" },
                values: new object[,]
                {
                    { 1, 1 },
                    { 2, 1 },
                    { 3, 2 },
                    { 4, 3 },
                    { 5, 3 },
                    { 1, 4 },
                    { 6, 5 },
                    { 7, 5 },
                    { 8, 6 },
                    { 9, 7 },
                    { 10, 7 },
                    { 2, 8 },
                    { 3, 9 },
                    { 4, 9 },
                    { 5, 10 },
                    { 6, 11 },
                    { 11, 11 }
                });

            migrationBuilder.CreateIndex(
                name: "ix_tickets_tour_id",
                table: "tickets",
                column: "tour_id");

            migrationBuilder.CreateIndex(
                name: "ix_tickets_visitor_id",
                table: "tickets",
                column: "visitor_id");

            migrationBuilder.CreateIndex(
                name: "ix_tour_exhibitions_exhibition_id",
                table: "tour_exhibitions",
                column: "exhibition_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tickets");

            migrationBuilder.DropTable(
                name: "tour_exhibitions");

            migrationBuilder.DropTable(
                name: "visitors");

            migrationBuilder.DropTable(
                name: "exhibitions");

            migrationBuilder.DropTable(
                name: "tours");
        }
    }
}
