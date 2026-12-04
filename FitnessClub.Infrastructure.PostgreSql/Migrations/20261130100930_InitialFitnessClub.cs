using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FitnessClub.Infrastructure.PostgreSql.Migrations
{
    /// <inheritdoc />
    public partial class InitialFitnessClub : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Clients",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PhoneNumber = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    SubscriptionStartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    SubscriptionEndDate = table.Column<DateOnly>(type: "date", nullable: false),
                    PassportNumber = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    FullName = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Gender = table.Column<int>(type: "integer", nullable: false),
                    BirthDate = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Clients", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Gyms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Gyms", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Specializations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Specializations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Trainers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    SpecializationId = table.Column<int>(type: "integer", nullable: false),
                    WorkExperience = table.Column<int>(type: "integer", nullable: false),
                    PassportNumber = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    FullName = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Gender = table.Column<int>(type: "integer", nullable: false),
                    BirthDate = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Trainers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Trainers_Specializations_SpecializationId",
                        column: x => x.SpecializationId,
                        principalTable: "Specializations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TrainingSessions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ClientId = table.Column<int>(type: "integer", nullable: false),
                    TrainerId = table.Column<int>(type: "integer", nullable: false),
                    StartsAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    EndsAt = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    GymId = table.Column<int>(type: "integer", nullable: false),
                    IsTrial = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TrainingSessions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TrainingSessions_Clients_ClientId",
                        column: x => x.ClientId,
                        principalTable: "Clients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TrainingSessions_Gyms_GymId",
                        column: x => x.GymId,
                        principalTable: "Gyms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_TrainingSessions_Trainers_TrainerId",
                        column: x => x.TrainerId,
                        principalTable: "Trainers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Clients",
                columns: new[] { "Id", "BirthDate", "FullName", "Gender", "PassportNumber", "PhoneNumber", "SubscriptionEndDate", "SubscriptionStartDate" },
                values: new object[,]
                {
                    { 1, new DateOnly(1995, 4, 12), "Андреев Алексей Сергеевич", 1, "4501 100001", "+7 900 100-00-01", new DateOnly(2026, 8, 26), new DateOnly(2026, 6, 27) },
                    { 2, new DateOnly(1999, 7, 5), "Беляева Мария Олеговна", 2, "4502 100002", "+7 900 100-00-02", new DateOnly(2026, 9, 15), new DateOnly(2026, 7, 27) },
                    { 3, new DateOnly(1992, 11, 21), "Васильев Дмитрий Игоревич", 1, "4503 100003", "+7 900 100-00-03", new DateOnly(2026, 9, 24), new DateOnly(2026, 5, 28) },
                    { 4, new DateOnly(1988, 2, 17), "Громова Елена Павловна", 2, "4504 100004", "+7 900 100-00-04", new DateOnly(2026, 8, 11), new DateOnly(2026, 3, 29) },
                    { 5, new DateOnly(1997, 9, 9), "Денисов Павел Андреевич", 1, "4505 100005", "+7 900 100-00-05", new DateOnly(2026, 9, 20), new DateOnly(2026, 7, 12) },
                    { 6, new DateOnly(1994, 6, 25), "Егорова Ольга Викторовна", 2, "4506 100006", "+7 900 100-00-06", new DateOnly(2026, 11, 14), new DateOnly(2026, 8, 16) },
                    { 7, new DateOnly(2000, 1, 13), "Жуков Игорь Романович", 1, "4507 100007", "+7 900 100-00-07", new DateOnly(2026, 12, 4), new DateOnly(2026, 9, 5) },
                    { 8, new DateOnly(2001, 8, 30), "Зайцева Анна Максимовна", 2, "4508 100008", "+7 900 100-00-08", new DateOnly(2026, 12, 14), new DateOnly(2026, 9, 15) },
                    { 9, new DateOnly(1986, 12, 3), "Иванов Сергей Петрович", 1, "4509 100009", "+7 900 100-00-09", new DateOnly(2026, 10, 15), new DateOnly(2026, 6, 17) },
                    { 10, new DateOnly(1998, 3, 28), "Козлова Мария Дмитриевна", 2, "4510 100010", "+7 900 100-00-10", new DateOnly(2027, 9, 24), new DateOnly(2026, 9, 24) }
                });

            migrationBuilder.InsertData(
                table: "Gyms",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Силовой зал" },
                    { 2, "Зал йоги" },
                    { 3, "Зал функционального тренинга" },
                    { 4, "Зал для кардио" },
                    { 5, "Зал пилатеса" },
                    { 6, "Зал растяжки" },
                    { 7, "Зал для кроссфита" },
                    { 8, "Зал для бокса" },
                    { 9, "Зал для реабилитации" },
                    { 10, "Зал тяжёлой атлетики" }
                });

            migrationBuilder.InsertData(
                table: "Specializations",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Силовой тренинг" },
                    { 2, "Йога" },
                    { 3, "Функциональный тренинг" },
                    { 4, "Кардиотренировки" },
                    { 5, "Пилатес" },
                    { 6, "Стретчинг" },
                    { 7, "Кроссфит" },
                    { 8, "Бокс" },
                    { 9, "Реабилитационный фитнес" },
                    { 10, "Тяжёлая атлетика" }
                });

            migrationBuilder.InsertData(
                table: "Trainers",
                columns: new[] { "Id", "BirthDate", "FullName", "Gender", "PassportNumber", "SpecializationId", "WorkExperience" },
                values: new object[,]
                {
                    { 11, new DateOnly(1991, 6, 15), "Соколов Артём Викторович", 1, "4601 200001", 1, 12 },
                    { 12, new DateOnly(1989, 3, 24), "Крылова Наталья Сергеевна", 2, "4602 200002", 2, 9 },
                    { 13, new DateOnly(1996, 11, 2), "Попов Максим Ильич", 1, "4603 200003", 3, 7 },
                    { 14, new DateOnly(1987, 7, 19), "Лебедева Дарья Александровна", 2, "4604 200004", 4, 6 },
                    { 15, new DateOnly(1983, 1, 30), "Новиков Артур Валерьевич", 1, "4605 200005", 5, 5 },
                    { 16, new DateOnly(1995, 9, 8), "Фёдорова Ксения Павловна", 2, "4606 200006", 6, 4 },
                    { 17, new DateOnly(1993, 12, 11), "Морозов Георгий Львович", 1, "4607 200007", 7, 3 },
                    { 18, new DateOnly(1998, 5, 27), "Волкова Ирина Дмитриевна", 2, "4608 200008", 8, 2 },
                    { 19, new DateOnly(2000, 2, 14), "Зайцев Роман Олегович", 1, "4609 200009", 9, 1 },
                    { 20, new DateOnly(1992, 8, 3), "Павлова Светлана Юрьевна", 2, "4610 200010", 10, 5 }
                });

            migrationBuilder.InsertData(
                table: "TrainingSessions",
                columns: new[] { "Id", "ClientId", "EndsAt", "GymId", "IsTrial", "StartsAt", "TrainerId" },
                values: new object[,]
                {
                    { 1, 6, new DateTime(2026, 9, 5, 11, 0, 0, 0, DateTimeKind.Unspecified), 1, false, new DateTime(2026, 9, 5, 10, 0, 0, 0, DateTimeKind.Unspecified), 12 },
                    { 2, 7, new DateTime(2026, 9, 12, 14, 0, 0, 0, DateTimeKind.Unspecified), 1, true, new DateTime(2026, 9, 12, 12, 0, 0, 0, DateTimeKind.Unspecified), 11 },
                    { 3, 8, new DateTime(2026, 9, 20, 19, 0, 0, 0, DateTimeKind.Unspecified), 1, false, new DateTime(2026, 9, 20, 18, 0, 0, 0, DateTimeKind.Unspecified), 11 },
                    { 4, 9, new DateTime(2026, 8, 8, 13, 0, 0, 0, DateTimeKind.Unspecified), 1, false, new DateTime(2026, 8, 8, 11, 0, 0, 0, DateTimeKind.Unspecified), 11 },
                    { 5, 10, new DateTime(2026, 10, 10, 16, 0, 0, 0, DateTimeKind.Unspecified), 1, true, new DateTime(2026, 10, 10, 15, 0, 0, 0, DateTimeKind.Unspecified), 11 },
                    { 6, 6, new DateTime(2026, 9, 25, 12, 30, 0, 0, DateTimeKind.Unspecified), 2, false, new DateTime(2026, 9, 25, 11, 30, 0, 0, DateTimeKind.Unspecified), 11 },
                    { 7, 7, new DateTime(2026, 9, 6, 12, 0, 0, 0, DateTimeKind.Unspecified), 2, false, new DateTime(2026, 9, 6, 11, 0, 0, 0, DateTimeKind.Unspecified), 11 },
                    { 8, 8, new DateTime(2026, 9, 9, 15, 0, 0, 0, DateTimeKind.Unspecified), 3, true, new DateTime(2026, 9, 9, 13, 0, 0, 0, DateTimeKind.Unspecified), 12 },
                    { 9, 9, new DateTime(2026, 9, 14, 18, 0, 0, 0, DateTimeKind.Unspecified), 4, false, new DateTime(2026, 9, 14, 17, 0, 0, 0, DateTimeKind.Unspecified), 12 },
                    { 10, 10, new DateTime(2026, 8, 16, 20, 0, 0, 0, DateTimeKind.Unspecified), 5, false, new DateTime(2026, 8, 16, 18, 0, 0, 0, DateTimeKind.Unspecified), 12 },
                    { 11, 6, new DateTime(2026, 10, 18, 20, 0, 0, 0, DateTimeKind.Unspecified), 6, false, new DateTime(2026, 10, 18, 19, 0, 0, 0, DateTimeKind.Unspecified), 12 },
                    { 12, 7, new DateTime(2026, 9, 8, 12, 0, 0, 0, DateTimeKind.Unspecified), 3, false, new DateTime(2026, 9, 8, 10, 0, 0, 0, DateTimeKind.Unspecified), 13 },
                    { 13, 8, new DateTime(2026, 9, 15, 17, 0, 0, 0, DateTimeKind.Unspecified), 4, false, new DateTime(2026, 9, 15, 16, 0, 0, 0, DateTimeKind.Unspecified), 13 },
                    { 14, 9, new DateTime(2026, 8, 19, 14, 0, 0, 0, DateTimeKind.Unspecified), 5, true, new DateTime(2026, 8, 19, 12, 0, 0, 0, DateTimeKind.Unspecified), 13 },
                    { 15, 10, new DateTime(2026, 10, 21, 21, 0, 0, 0, DateTimeKind.Unspecified), 6, false, new DateTime(2026, 10, 21, 20, 0, 0, 0, DateTimeKind.Unspecified), 13 },
                    { 16, 6, new DateTime(2026, 9, 11, 16, 0, 0, 0, DateTimeKind.Unspecified), 4, false, new DateTime(2026, 9, 11, 14, 0, 0, 0, DateTimeKind.Unspecified), 14 },
                    { 17, 7, new DateTime(2026, 9, 17, 20, 0, 0, 0, DateTimeKind.Unspecified), 5, true, new DateTime(2026, 9, 17, 19, 0, 0, 0, DateTimeKind.Unspecified), 14 },
                    { 18, 8, new DateTime(2026, 8, 22, 12, 0, 0, 0, DateTimeKind.Unspecified), 6, false, new DateTime(2026, 8, 22, 10, 0, 0, 0, DateTimeKind.Unspecified), 14 },
                    { 19, 9, new DateTime(2026, 9, 13, 9, 0, 0, 0, DateTimeKind.Unspecified), 5, false, new DateTime(2026, 9, 13, 8, 0, 0, 0, DateTimeKind.Unspecified), 15 },
                    { 20, 10, new DateTime(2026, 10, 24, 20, 0, 0, 0, DateTimeKind.Unspecified), 6, true, new DateTime(2026, 10, 24, 18, 0, 0, 0, DateTimeKind.Unspecified), 15 }
                });

            migrationBuilder.Sql("""
                UPDATE "Clients"
                SET "SubscriptionStartDate" = "SubscriptionStartDate" + (CURRENT_DATE - DATE '2026-09-25'),
                    "SubscriptionEndDate" = "SubscriptionEndDate" + (CURRENT_DATE - DATE '2026-09-25');

                UPDATE "TrainingSessions"
                SET "StartsAt" = "StartsAt" + age(date_trunc('month', LOCALTIMESTAMP), TIMESTAMP '2026-09-01'),
                    "EndsAt" = "EndsAt" + age(date_trunc('month', LOCALTIMESTAMP), TIMESTAMP '2026-09-01');
                """);

            migrationBuilder.CreateIndex(
                name: "IX_Clients_PassportNumber",
                table: "Clients",
                column: "PassportNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Clients_SubscriptionEndDate",
                table: "Clients",
                column: "SubscriptionEndDate");

            migrationBuilder.CreateIndex(
                name: "IX_Gyms_Name",
                table: "Gyms",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Specializations_Name",
                table: "Specializations",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Trainers_PassportNumber",
                table: "Trainers",
                column: "PassportNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Trainers_SpecializationId",
                table: "Trainers",
                column: "SpecializationId");

            migrationBuilder.CreateIndex(
                name: "IX_TrainingSessions_ClientId",
                table: "TrainingSessions",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_TrainingSessions_GymId_StartsAt",
                table: "TrainingSessions",
                columns: new[] { "GymId", "StartsAt" });

            migrationBuilder.CreateIndex(
                name: "IX_TrainingSessions_TrainerId",
                table: "TrainingSessions",
                column: "TrainerId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TrainingSessions");

            migrationBuilder.DropTable(
                name: "Clients");

            migrationBuilder.DropTable(
                name: "Gyms");

            migrationBuilder.DropTable(
                name: "Trainers");

            migrationBuilder.DropTable(
                name: "Specializations");
        }
    }
}
