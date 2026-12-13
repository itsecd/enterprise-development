using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Museum.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Exhibitions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Theme = table.Column<int>(type: "int", nullable: false),
                    HallNumber = table.Column<int>(type: "int", nullable: false),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Exhibitions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Tours",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StartDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Duration = table.Column<TimeSpan>(type: "time", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tours", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Visitors",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BirthDate = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Visitors", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TourExhibitions",
                columns: table => new
                {
                    TourId = table.Column<int>(type: "int", nullable: false),
                    ExhibitionId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TourExhibitions", x => new { x.TourId, x.ExhibitionId });
                    table.ForeignKey(
                        name: "FK_TourExhibitions_Exhibitions_ExhibitionId",
                        column: x => x.ExhibitionId,
                        principalTable: "Exhibitions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TourExhibitions_Tours_TourId",
                        column: x => x.TourId,
                        principalTable: "Tours",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Tickets",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TourId = table.Column<int>(type: "int", nullable: false),
                    VisitorId = table.Column<int>(type: "int", nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tickets", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Tickets_Tours_TourId",
                        column: x => x.TourId,
                        principalTable: "Tours",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Tickets_Visitors_VisitorId",
                        column: x => x.VisitorId,
                        principalTable: "Visitors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Exhibitions",
                columns: new[] { "Id", "EndDate", "HallNumber", "Name", "StartDate", "Theme" },
                values: new object[,]
                {
                    { 1, new DateOnly(2026, 1, 31), 1, "Выставка 1", new DateOnly(2026, 1, 1), 0 },
                    { 2, new DateOnly(2026, 1, 31), 2, "Выставка 2", new DateOnly(2026, 1, 1), 1 },
                    { 3, new DateOnly(2026, 1, 31), 1, "Выставка 3", new DateOnly(2026, 1, 1), 0 },
                    { 4, new DateOnly(2026, 1, 31), 3, "Выставка 4", new DateOnly(2026, 1, 1), 3 },
                    { 5, new DateOnly(2026, 1, 31), 3, "Выставка 5", new DateOnly(2026, 1, 1), 3 },
                    { 6, new DateOnly(2026, 1, 31), 2, "Выставка 6", new DateOnly(2026, 1, 1), 1 },
                    { 7, new DateOnly(2026, 1, 31), 4, "Выставка 7", new DateOnly(2026, 1, 1), 2 },
                    { 8, new DateOnly(2026, 1, 31), 5, "Выставка 8", new DateOnly(2026, 1, 1), 4 },
                    { 9, new DateOnly(2026, 1, 31), 4, "Выставка 9", new DateOnly(2026, 1, 1), 2 },
                    { 10, new DateOnly(2026, 1, 31), 5, "Выставка 10", new DateOnly(2026, 1, 1), 4 }
                });

            migrationBuilder.InsertData(
                table: "Tours",
                columns: new[] { "Id", "Duration", "StartDateTime" },
                values: new object[,]
                {
                    { 1, new TimeSpan(0, 1, 0, 0, 0), new DateTime(2026, 1, 10, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, new TimeSpan(0, 1, 0, 0, 0), new DateTime(2026, 1, 10, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3, new TimeSpan(0, 1, 0, 0, 0), new DateTime(2026, 1, 11, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 4, new TimeSpan(0, 1, 0, 0, 0), new DateTime(2026, 1, 12, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 5, new TimeSpan(0, 1, 0, 0, 0), new DateTime(2026, 1, 12, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 6, new TimeSpan(0, 1, 0, 0, 0), new DateTime(2026, 1, 13, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 7, new TimeSpan(0, 1, 0, 0, 0), new DateTime(2026, 1, 14, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 8, new TimeSpan(0, 1, 0, 0, 0), new DateTime(2026, 1, 15, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 9, new TimeSpan(0, 1, 0, 0, 0), new DateTime(2026, 1, 16, 10, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 10, new TimeSpan(0, 1, 0, 0, 0), new DateTime(2026, 1, 17, 10, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "Visitors",
                columns: new[] { "Id", "BirthDate", "FullName", "Phone" },
                values: new object[,]
                {
                    { 1, new DateOnly(1990, 1, 1), "Анна Иванова", "+79990000001" },
                    { 2, new DateOnly(1990, 1, 2), "Борис Петров", "+79990000002" },
                    { 3, new DateOnly(1990, 1, 3), "Вера Смирнова", "+79990000003" },
                    { 4, new DateOnly(1990, 1, 4), "Галина Орлова", "+79990000004" },
                    { 5, new DateOnly(1990, 1, 5), "Дмитрий Соколов", "+79990000005" },
                    { 6, new DateOnly(1990, 1, 6), "Елена Кузнецова", "+79990000006" },
                    { 7, new DateOnly(1990, 1, 7), "Жанна Волкова", "+79990000007" },
                    { 8, new DateOnly(1990, 1, 8), "Зоя Алексеева", "+79990000008" },
                    { 9, new DateOnly(1990, 1, 9), "Иван Морозов", "+79990000009" },
                    { 10, new DateOnly(1990, 1, 10), "Кира Федорова", "+79990000010" }
                });

            migrationBuilder.InsertData(
                table: "Tickets",
                columns: new[] { "Id", "Price", "TourId", "Type", "VisitorId" },
                values: new object[,]
                {
                    { 1, 100m, 1, 0, 3 },
                    { 2, 100m, 1, 0, 2 },
                    { 3, 100m, 1, 0, 1 },
                    { 4, 100m, 2, 0, 2 },
                    { 5, 100m, 2, 0, 4 },
                    { 6, 100m, 3, 0, 5 },
                    { 7, 100m, 4, 0, 6 },
                    { 8, 100m, 5, 0, 7 },
                    { 9, 100m, 5, 0, 8 },
                    { 10, 100m, 6, 0, 9 },
                    { 11, 100m, 7, 0, 10 },
                    { 12, 100m, 8, 0, 1 }
                });

            migrationBuilder.InsertData(
                table: "TourExhibitions",
                columns: new[] { "ExhibitionId", "TourId" },
                values: new object[,]
                {
                    { 1, 1 },
                    { 2, 1 },
                    { 1, 2 },
                    { 3, 2 },
                    { 3, 3 },
                    { 4, 4 },
                    { 5, 5 },
                    { 6, 6 },
                    { 7, 7 },
                    { 8, 8 },
                    { 9, 9 },
                    { 10, 10 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_TourId",
                table: "Tickets",
                column: "TourId");

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_VisitorId",
                table: "Tickets",
                column: "VisitorId");

            migrationBuilder.CreateIndex(
                name: "IX_TourExhibitions_ExhibitionId",
                table: "TourExhibitions",
                column: "ExhibitionId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Tickets");

            migrationBuilder.DropTable(
                name: "TourExhibitions");

            migrationBuilder.DropTable(
                name: "Visitors");

            migrationBuilder.DropTable(
                name: "Exhibitions");

            migrationBuilder.DropTable(
                name: "Tours");
        }
    }
}
