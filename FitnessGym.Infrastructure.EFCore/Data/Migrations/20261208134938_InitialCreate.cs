using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FitnessGym.Infrastructure.EFCore.Data.Migrations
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
                name: "persons",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    passport_number = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    full_name = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    gender = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    birth_date = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_persons", x => x.id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "specializations",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    name = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_specializations", x => x.id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "users",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    username = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    password_hash = table.Column<string>(type: "varchar(256)", maxLength: 256, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_users", x => x.id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "clients",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false),
                    phone = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    subscription_start = table.Column<DateOnly>(type: "date", nullable: false),
                    subscription_end = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_persons", x => x.id);
                    table.ForeignKey(
                        name: "fk_clients_persons_id",
                        column: x => x.id,
                        principalTable: "persons",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "trainers",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false),
                    specialization_id = table.Column<int>(type: "int", nullable: false),
                    experience_years = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_persons", x => x.id);
                    table.ForeignKey(
                        name: "fk_trainers_persons_id",
                        column: x => x.id,
                        principalTable: "persons",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_trainers_specializations_specialization_id",
                        column: x => x.specialization_id,
                        principalTable: "specializations",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "training_sessions",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    client_id = table.Column<int>(type: "int", nullable: false),
                    trainer_id = table.Column<int>(type: "int", nullable: false),
                    starts_training = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    ends_training = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    hall_name = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    is_trial = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_training_sessions", x => x.id);
                    table.ForeignKey(
                        name: "fk_training_sessions_clients_client_id",
                        column: x => x.client_id,
                        principalTable: "clients",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_training_sessions_trainers_trainer_id",
                        column: x => x.trainer_id,
                        principalTable: "trainers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.InsertData(
                table: "persons",
                columns: new[] { "id", "birth_date", "full_name", "gender", "passport_number" },
                values: new object[,]
                {
                    { 1, new DateOnly(1988, 3, 14), "Гусев Роман Валерьевич", "Male", "5101 111001" },
                    { 2, new DateOnly(1995, 7, 22), "Ершова Полина Дмитриевна", "Female", "5102 111002" },
                    { 3, new DateOnly(1979, 11, 5), "Медведев Артур Игоревич", "Male", "5103 111003" },
                    { 4, new DateOnly(1992, 1, 30), "Соколова Виктория Андреевна", "Female", "5104 111004" },
                    { 5, new DateOnly(2000, 9, 9), "Фролов Никита Сергеевич", "Male", "5105 111005" },
                    { 6, new DateOnly(1985, 5, 18), "Афанасьев Владислав Игоревич", "Male", "5106 111006" },
                    { 7, new DateOnly(1998, 12, 3), "Григорьева Валерия Павловна", "Female", "5107 111007" },
                    { 8, new DateOnly(1990, 6, 25), "Комарова Дарья Алексеевна", "Female", "5108 111008" },
                    { 9, new DateOnly(1983, 8, 11), "Степанов Егор Олегович", "Male", "5109 111009" },
                    { 10, new DateOnly(2002, 2, 17), "Филиппова Алёна Максимовна", "Female", "5110 111010" },
                    { 11, new DateOnly(2003, 4, 20), "Данилов Кирилл Андреевич", "Male", "5111 111011" },
                    { 12, new DateOnly(1996, 10, 8), "Никитина София Романовна", "Female", "5112 111012" },
                    { 101, new DateOnly(1991, 4, 2), "Тарасов Андрей Викторович", "Male", "5201 222001" },
                    { 102, new DateOnly(1987, 9, 19), "Громова Елена Сергеевна", "Female", "5202 222002" },
                    { 103, new DateOnly(1999, 12, 14), "Белов Максим Олегович", "Male", "5203 222003" },
                    { 104, new DateOnly(1982, 2, 8), "Орлова Наталья Ивановна", "Female", "5204 222004" },
                    { 105, new DateOnly(1978, 7, 21), "Крылов Дмитрий Андреевич", "Male", "5205 222005" },
                    { 106, new DateOnly(1993, 5, 16), "Соловьёва Анна Михайловна", "Female", "5206 222006" },
                    { 107, new DateOnly(1986, 11, 30), "Николаев Артём Павлович", "Male", "5207 222007" },
                    { 108, new DateOnly(1989, 8, 25), "Романова Екатерина Дмитриевна", "Female", "5208 222008" },
                    { 109, new DateOnly(2001, 1, 7), "Виноградов Сергей Николаевич", "Male", "5209 222009" },
                    { 110, new DateOnly(1994, 6, 12), "Полякова Марина Владимировна", "Female", "5210 222010" },
                    { 111, new DateOnly(1975, 3, 4), "Тихонов Игорь Алексеевич", "Male", "5211 222011" },
                    { 112, new DateOnly(1984, 10, 23), "Киселёва Ольга Андреевна", "Female", "5212 222012" }
                });

            migrationBuilder.InsertData(
                table: "specializations",
                columns: new[] { "id", "name" },
                values: new object[,]
                {
                    { 1, "Аэробика" },
                    { 2, "Аквааэробика" },
                    { 3, "Бодибилдинг" },
                    { 4, "Пауэрлифтинг" },
                    { 5, "Кроссфит" },
                    { 6, "Йога" },
                    { 7, "Пилатес" },
                    { 8, "Стретчинг" },
                    { 9, "Единоборства" },
                    { 10, "Танцы" }
                });

            migrationBuilder.InsertData(
                table: "users",
                columns: new[] { "id", "password_hash", "username" },
                values: new object[] { 1, "AQAAAAEAAYagAAAAEEKtzNr7O60VN+CzeY0pQZqpn0LxdVPC7cTL8gt3czTrqdDVsnDarYkqrVeQkumz5g==", "admin" });

            migrationBuilder.InsertData(
                table: "clients",
                columns: new[] { "id", "phone", "subscription_end", "subscription_start" },
                values: new object[,]
                {
                    { 1, "+7 (900) 200-10-01", new DateOnly(2026, 4, 30), new DateOnly(2026, 2, 14) },
                    { 2, "+7 (900) 200-10-02", new DateOnly(2026, 5, 12), new DateOnly(2026, 3, 16) },
                    { 3, "+7 (900) 200-10-03", new DateOnly(2026, 4, 5), new DateOnly(2025, 11, 16) },
                    { 4, "+7 (900) 200-10-04", new DateOnly(2026, 5, 8), new DateOnly(2026, 1, 15) },
                    { 5, "+7 (900) 200-10-05", new DateOnly(2026, 5, 14), new DateOnly(2026, 3, 31) },
                    { 6, "+7 (900) 200-10-06", new DateOnly(2026, 7, 14), new DateOnly(2026, 4, 15) },
                    { 7, "+7 (900) 200-10-07", new DateOnly(2026, 7, 29), new DateOnly(2026, 4, 30) },
                    { 8, "+7 (900) 200-10-08", new DateOnly(2026, 6, 14), new DateOnly(2026, 2, 14) },
                    { 9, "+7 (900) 200-10-09", new DateOnly(2026, 9, 12), new DateOnly(2026, 3, 16) },
                    { 10, "+7 (900) 200-10-10", new DateOnly(2026, 11, 11), new DateOnly(2026, 5, 14) },
                    { 11, "+7 (900) 200-10-11", new DateOnly(2026, 8, 23), new DateOnly(2026, 5, 25) },
                    { 12, "+7 (900) 200-10-12", new DateOnly(2026, 9, 2), new DateOnly(2026, 6, 4) }
                });

            migrationBuilder.InsertData(
                table: "trainers",
                columns: new[] { "id", "experience_years", "specialization_id" },
                values: new object[,]
                {
                    { 101, 4, 5 },
                    { 102, 6, 6 },
                    { 103, 3, 9 },
                    { 104, 9, 7 },
                    { 105, 11, 4 },
                    { 106, 5, 8 },
                    { 107, 8, 9 },
                    { 108, 7, 10 },
                    { 109, 2, 2 },
                    { 110, 5, 1 },
                    { 111, 13, 3 },
                    { 112, 6, 5 }
                });

            migrationBuilder.InsertData(
                table: "training_sessions",
                columns: new[] { "id", "client_id", "ends_training", "hall_name", "is_trial", "starts_training", "trainer_id" },
                values: new object[,]
                {
                    { 1, 6, new DateTime(2026, 5, 6, 11, 0, 0, 0, DateTimeKind.Unspecified), "Gym", false, new DateTime(2026, 5, 6, 10, 0, 0, 0, DateTimeKind.Unspecified), 101 },
                    { 2, 7, new DateTime(2026, 5, 13, 13, 0, 0, 0, DateTimeKind.Unspecified), "Gym", false, new DateTime(2026, 5, 13, 12, 0, 0, 0, DateTimeKind.Unspecified), 102 },
                    { 3, 8, new DateTime(2026, 5, 21, 19, 0, 0, 0, DateTimeKind.Unspecified), "Gym", true, new DateTime(2026, 5, 21, 18, 0, 0, 0, DateTimeKind.Unspecified), 103 },
                    { 4, 9, new DateTime(2026, 4, 7, 12, 0, 0, 0, DateTimeKind.Unspecified), "Gym", false, new DateTime(2026, 4, 7, 11, 0, 0, 0, DateTimeKind.Unspecified), 101 },
                    { 5, 10, new DateTime(2026, 6, 8, 16, 0, 0, 0, DateTimeKind.Unspecified), "Gym", false, new DateTime(2026, 6, 8, 15, 0, 0, 0, DateTimeKind.Unspecified), 101 },
                    { 6, 9, new DateTime(2026, 5, 15, 12, 20, 0, 0, DateTimeKind.Utc), "YogaRoom", false, new DateTime(2026, 5, 15, 11, 20, 0, 0, DateTimeKind.Utc), 104 },
                    { 7, 1, new DateTime(2026, 5, 15, 11, 45, 0, 0, DateTimeKind.Utc), "Ring", false, new DateTime(2026, 5, 15, 10, 30, 0, 0, DateTimeKind.Utc), 105 },
                    { 8, 6, new DateTime(2026, 5, 4, 10, 0, 0, 0, DateTimeKind.Unspecified), "Pool", false, new DateTime(2026, 5, 4, 9, 0, 0, 0, DateTimeKind.Unspecified), 101 },
                    { 9, 7, new DateTime(2026, 5, 9, 15, 0, 0, 0, DateTimeKind.Unspecified), "YogaRoom", false, new DateTime(2026, 5, 9, 14, 0, 0, 0, DateTimeKind.Unspecified), 102 },
                    { 10, 8, new DateTime(2026, 4, 12, 17, 0, 0, 0, DateTimeKind.Unspecified), "DanceHall", true, new DateTime(2026, 4, 12, 16, 0, 0, 0, DateTimeKind.Unspecified), 103 },
                    { 11, 9, new DateTime(2026, 5, 18, 20, 0, 0, 0, DateTimeKind.Unspecified), "Pool", false, new DateTime(2026, 5, 18, 19, 0, 0, 0, DateTimeKind.Unspecified), 101 },
                    { 12, 10, new DateTime(2026, 4, 23, 8, 0, 0, 0, DateTimeKind.Unspecified), "Ring", false, new DateTime(2026, 4, 23, 7, 0, 0, 0, DateTimeKind.Unspecified), 102 },
                    { 13, 6, new DateTime(2026, 5, 25, 12, 0, 0, 0, DateTimeKind.Unspecified), "Pool", false, new DateTime(2026, 5, 25, 11, 0, 0, 0, DateTimeKind.Unspecified), 103 },
                    { 14, 7, new DateTime(2026, 4, 15, 21, 0, 0, 0, DateTimeKind.Unspecified), "CardioZone", false, new DateTime(2026, 4, 15, 20, 0, 0, 0, DateTimeKind.Unspecified), 101 },
                    { 15, 8, new DateTime(2026, 6, 5, 13, 0, 0, 0, DateTimeKind.Unspecified), "Pool", true, new DateTime(2026, 6, 5, 12, 0, 0, 0, DateTimeKind.Unspecified), 102 },
                    { 16, 9, new DateTime(2026, 6, 11, 18, 0, 0, 0, DateTimeKind.Unspecified), "Ring", false, new DateTime(2026, 6, 11, 17, 0, 0, 0, DateTimeKind.Unspecified), 103 },
                    { 17, 10, new DateTime(2026, 5, 20, 9, 0, 0, 0, DateTimeKind.Unspecified), "CardioZone", false, new DateTime(2026, 5, 20, 8, 0, 0, 0, DateTimeKind.Unspecified), 104 },
                    { 18, 6, new DateTime(2026, 5, 27, 14, 0, 0, 0, DateTimeKind.Unspecified), "DanceHall", false, new DateTime(2026, 5, 27, 13, 0, 0, 0, DateTimeKind.Unspecified), 101 },
                    { 19, 7, new DateTime(2026, 5, 3, 11, 0, 0, 0, DateTimeKind.Unspecified), "YogaRoom", false, new DateTime(2026, 5, 3, 10, 0, 0, 0, DateTimeKind.Unspecified), 102 },
                    { 20, 8, new DateTime(2026, 4, 19, 16, 0, 0, 0, DateTimeKind.Unspecified), "Gym", false, new DateTime(2026, 4, 19, 15, 0, 0, 0, DateTimeKind.Unspecified), 104 },
                    { 21, 9, new DateTime(2026, 6, 14, 19, 0, 0, 0, DateTimeKind.Unspecified), "YogaRoom", true, new DateTime(2026, 6, 14, 18, 0, 0, 0, DateTimeKind.Unspecified), 105 },
                    { 22, 10, new DateTime(2026, 5, 22, 8, 0, 0, 0, DateTimeKind.Unspecified), "Pool", false, new DateTime(2026, 5, 22, 7, 0, 0, 0, DateTimeKind.Unspecified), 106 },
                    { 23, 6, new DateTime(2026, 4, 9, 17, 0, 0, 0, DateTimeKind.Unspecified), "DanceHall", false, new DateTime(2026, 4, 9, 16, 0, 0, 0, DateTimeKind.Unspecified), 107 },
                    { 24, 7, new DateTime(2026, 5, 15, 21, 0, 0, 0, DateTimeKind.Unspecified), "CardioZone", false, new DateTime(2026, 5, 15, 20, 0, 0, 0, DateTimeKind.Unspecified), 108 },
                    { 25, 8, new DateTime(2026, 6, 25, 10, 0, 0, 0, DateTimeKind.Unspecified), "Gym", true, new DateTime(2026, 6, 25, 9, 0, 0, 0, DateTimeKind.Unspecified), 109 },
                    { 26, 9, new DateTime(2026, 4, 28, 19, 0, 0, 0, DateTimeKind.Unspecified), "Pool", false, new DateTime(2026, 4, 28, 18, 0, 0, 0, DateTimeKind.Unspecified), 110 }
                });

            migrationBuilder.CreateIndex(
                name: "ix_persons_passport_number",
                table: "persons",
                column: "passport_number",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_specializations_name",
                table: "specializations",
                column: "name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_trainers_specialization_id",
                table: "trainers",
                column: "specialization_id");

            migrationBuilder.CreateIndex(
                name: "ix_training_sessions_client_id",
                table: "training_sessions",
                column: "client_id");

            migrationBuilder.CreateIndex(
                name: "ix_training_sessions_trainer_id",
                table: "training_sessions",
                column: "trainer_id");

            migrationBuilder.CreateIndex(
                name: "ix_users_username",
                table: "users",
                column: "username",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "training_sessions");

            migrationBuilder.DropTable(
                name: "users");

            migrationBuilder.DropTable(
                name: "clients");

            migrationBuilder.DropTable(
                name: "trainers");

            migrationBuilder.DropTable(
                name: "persons");

            migrationBuilder.DropTable(
                name: "specializations");
        }
    }
}
