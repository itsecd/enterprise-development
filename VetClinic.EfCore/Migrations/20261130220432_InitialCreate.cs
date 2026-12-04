using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace VetClinic.EfCore.Migrations;

/// <inheritdoc />
public partial class InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterDatabase()
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "breeds",
            columns: table => new
            {
                id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                title = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                type = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_breeds", x => x.id);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "owners",
            columns: table => new
            {
                id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                full_name = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                phone = table.Column<string>(type: "varchar(30)", maxLength: 30, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                adress = table.Column<string>(type: "varchar(250)", maxLength: 250, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4")
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_owners", x => x.id);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "specializations",
            columns: table => new
            {
                id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                title = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                target_species = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4")
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_specializations", x => x.id);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "pets",
            columns: table => new
            {
                id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                name = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                type = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                birth_date = table.Column<DateOnly>(type: "date", nullable: false),
                breed_id = table.Column<int>(type: "int", nullable: false),
                weight = table.Column<decimal>(type: "decimal(65,30)", nullable: true),
                owner_id = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_pets", x => x.id);
                table.ForeignKey(
                    name: "fk_pets_breeds_breed_id",
                    column: x => x.breed_id,
                    principalTable: "breeds",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_pets_owners_owner_id",
                    column: x => x.owner_id,
                    principalTable: "owners",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "services",
            columns: table => new
            {
                id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                title = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                price = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                specialization_id = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_services", x => x.id);
                table.ForeignKey(
                    name: "fk_services_specializations_specialization_id",
                    column: x => x.specialization_id,
                    principalTable: "specializations",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "vets",
            columns: table => new
            {
                id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                full_name = table.Column<string>(type: "varchar(150)", maxLength: 150, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                passport_number = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                birth_date = table.Column<DateOnly>(type: "date", nullable: false),
                expirience_years = table.Column<int>(type: "int", nullable: false),
                specialization_id = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_vets", x => x.id);
                table.ForeignKey(
                    name: "fk_vets_specializations_specialization_id",
                    column: x => x.specialization_id,
                    principalTable: "specializations",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "appointments",
            columns: table => new
            {
                id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                date_time = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                diagnosis = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4"),
                pet_id = table.Column<int>(type: "int", nullable: false),
                vet_id = table.Column<int>(type: "int", nullable: false),
                room_number = table.Column<int>(type: "int", nullable: false),
                service_id = table.Column<int>(type: "int", nullable: false),
                repeat_visit_indicator = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true)
                    .Annotation("MySql:CharSet", "utf8mb4")
            },
            constraints: table =>
            {
                table.PrimaryKey("pk_appointments", x => x.id);
                table.ForeignKey(
                    name: "fk_appointments_pets_pet_id",
                    column: x => x.pet_id,
                    principalTable: "pets",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "fk_appointments_services_service_id",
                    column: x => x.service_id,
                    principalTable: "services",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "fk_appointments_vets_vet_id",
                    column: x => x.vet_id,
                    principalTable: "vets",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            })
            .Annotation("MySql:CharSet", "utf8mb4");

        migrationBuilder.InsertData(
            table: "breeds",
            columns: new[] { "id", "title", "type" },
            values: new object[,]
            {
                { 1, "Мейн-кун", 0 },
                { 2, "Сиамская", 0 },
                { 3, "Британская короткошерстная", 0 },
                { 4, "Немецкая овчарка", 1 },
                { 5, "Лабрадор-ретривер", 1 },
                { 6, "Джек-рассел-терьер", 1 },
                { 7, "Сизый голубь", 2 },
                { 8, "Почтовый белый", 2 },
                { 9, "Якобин", 2 },
                { 10, "Ангорский кролик", 3 },
                { 11, "Голландский вислоухий", 3 },
                { 12, "Калифорнийский кролик", 3 },
                { 13, "Орловский рысак", 4 },
                { 14, "Арабская чистокровная", 4 },
                { 15, "Фризская", 4 }
            });

        migrationBuilder.InsertData(
            table: "owners",
            columns: new[] { "id", "adress", "full_name", "phone" },
            values: new object[,]
            {
                { 1, "ул. Ленина, д. 10", "Иванов Иван Иванович", "+7 (999) 111-22-33" },
                { 2, "ул. Садовая, д. 24", "Петрова Анна Сергеевна", "+7 (999) 444-55-66" },
                { 3, "пр. Мира, д. 5", "Сидоров Пётр Петрович", "+7 (999) 777-88-99" },
                { 4, "ул. Гагарина, д. 12", "Кузнецова Ольга Владимировна", "+7 (999) 222-33-44" },
                { 5, "ул. Чехова, д. 8", "Смирнов Дмитрий Александрович", "+7 (999) 555-66-77" },
                { 6, "ул. Пушкина, д. 15", "Васильева Елена Николаевна", "+7 (999) 888-99-00" },
                { 7, "ул. Новая, д. 3", "Попов Сергей Игоревич", "+7 (999) 333-44-55" },
                { 8, "ул. Полевая, д. 21", "Михайлова Татьяна Юрьевна", "+7 (999) 666-77-88" },
                { 9, "ул. Лесная, д. 4", "Федоров Андрей Олегович", "+7 (999) 999-00-11" },
                { 10, "ул. Набережная, д. 30", "Морозова Наталья Сергеевна", "+7 (999) 123-98-76" },
                { 11, "ул. Первомайская, д. 23", "Иванов Сергей Викторович", "+7 (999) 477-55-66" }
            });

        migrationBuilder.InsertData(
            table: "specializations",
            columns: new[] { "id", "target_species", "title" },
            values: new object[,]
            {
                { 1, "Cat", "Терапевт-фелинолог" },
                { 2, "Cat", "Хирург-онколог кошачьих отделений" },
                { 3, "Dog", "Кинолог-терапевт" },
                { 4, "Dog", "Травматолог-ортопед собак крупных пород" },
                { 5, "Pigeon", "Ветеринар-орнитолог" },
                { 6, "Pigeon", "Хирург-авиарлог" },
                { 7, "Rabbit", "Ветеринар-ратолог" },
                { 8, "Rabbit", "Стоматолог-родентолог" },
                { 9, "Horse", "Ветеринар-ипполог" },
                { 10, "Horse", "Ортопед-подолог" }
            });

        migrationBuilder.InsertData(
            table: "pets",
            columns: new[] { "id", "birth_date", "breed_id", "name", "owner_id", "type", "weight" },
            values: new object[,]
            {
                { 1, new DateOnly(2022, 4, 10), 1, "Барсик", 1, "Cat", 6.5m },
                { 2, new DateOnly(2023, 6, 15), 2, "Мурка", 2, "Cat", 4m },
                { 3, new DateOnly(2025, 1, 20), 3, "Симба", 3, "Cat", 4.8m },
                { 4, new DateOnly(2020, 11, 5), 4, "Шарик", 1, "Dog", 30.5m },
                { 5, new DateOnly(2021, 8, 25), 5, "Рекс", 4, "Dog", 28.5m },
                { 6, new DateOnly(2024, 3, 14), 6, "Граф", 5, "Dog", 8.7m },
                { 7, new DateOnly(2025, 5, 12), 7, "Кеша", 6, "Pigeon", 0.65m },
                { 8, new DateOnly(2024, 7, 19), 8, "Ворчун", 7, "Pigeon", 0.8m },
                { 9, new DateOnly(2026, 2, 1), 9, "Пират", 8, "Pigeon", 1.15m },
                { 10, new DateOnly(2023, 10, 1), 10, "Пушок", 2, "Rabbit", 3.7m },
                { 11, new DateOnly(2024, 12, 11), 11, "Снежок", 9, "Rabbit", 2.3m },
                { 12, new DateOnly(2025, 4, 3), 12, "Банни", 10, "Rabbit", 4.5m },
                { 13, new DateOnly(2019, 5, 20), 13, "Буцефал", 4, "Horse", 450m },
                { 14, new DateOnly(2021, 9, 15), 14, "Искра", 7, "Horse", 420m },
                { 15, new DateOnly(2020, 6, 30), 15, "Тайфон", 10, "Horse", 510m },
                { 16, new DateOnly(2020, 4, 10), 1, "Мурзик", 11, "Cat", 6m },
                { 17, new DateOnly(2023, 9, 15), 14, "Боцик", 11, "Horse", 375m }
            });

        migrationBuilder.InsertData(
            table: "services",
            columns: new[] { "id", "price", "specialization_id", "title" },
            values: new object[,]
            {
                { 1, 1000m, 1, "Первичный осмотр и термометрия кошек" },
                { 2, 1500m, 1, "Комплексная вакцинация кошачьих" },
                { 3, 1800m, 1, "Гигиеническая чистка зубов кошкам" },
                { 4, 1200m, 3, "Клинический осмотр и консультация собак" },
                { 5, 1700m, 3, "Комплексная вакцинация собак (с бешенством)" },
                { 6, 2500m, 3, "УЗИ органов брюшной полости собак" },
                { 7, 900m, 5, "Осмотр птицы и микроскопия мазка" },
                { 8, 800m, 5, "Коррекция (подрезка) переросшего клюва" },
                { 9, 1100m, 5, "Лабораторный анализ оперения на паразитов" },
                { 10, 950m, 7, "Прием ратолога и визуальная диагностика" },
                { 11, 1300m, 7, "Коррекция и подпилка резцов у грызунов" },
                { 12, 1100m, 7, "Вакцинация кроликов от ВГБК и миксоматоза" },
                { 13, 4000m, 9, "Выездной осмотр и аускультация лошади" },
                { 14, 5000m, 9, "Расчистка и ортопедическая обработка копыт" },
                { 15, 6500m, 9, "Рентгенография конечностей лошади" }
            });

        migrationBuilder.InsertData(
            table: "vets",
            columns: new[] { "id", "birth_date", "expirience_years", "full_name", "passport_number", "specialization_id" },
            values: new object[,]
            {
                { 1, new DateOnly(1980, 5, 12), 20, "Др. Алексей Айболит", "4511 111111", 1 },
                { 2, new DateOnly(1990, 8, 14), 6, "Др. Степан Котов", "4511 222222", 2 },
                { 3, new DateOnly(1985, 11, 23), 12, "Др. Елена Быкова", "4512 333333", 3 },
                { 4, new DateOnly(1993, 1, 19), 4, "Др. Михаил Шариков", "4512 444444", 4 },
                { 5, new DateOnly(1992, 7, 4), 6, "Др. Анна Смит", "4514 777777", 5 },
                { 6, new DateOnly(1983, 4, 27), 15, "Др. Григорий Птицын", "4514 888888", 6 },
                { 7, new DateOnly(1988, 9, 30), 10, "Др. Кэррот Роджерс", "4515 999999", 7 },
                { 8, new DateOnly(1995, 2, 10), 3, "Др. Ольга Ушастая", "4515 000000", 8 },
                { 9, new DateOnly(1978, 3, 15), 25, "Др. Иван Дулиттл", "4513 555555", 9 },
                { 10, new DateOnly(1989, 12, 5), 9, "Др. Ксения Конева", "4513 666666", 10 }
            });

        migrationBuilder.InsertData(
            table: "appointments",
            columns: new[] { "id", "date_time", "diagnosis", "pet_id", "repeat_visit_indicator", "room_number", "service_id", "vet_id" },
            values: new object[,]
            {
                { 1, new DateTime(2026, 9, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), "Здоров", 1, "Not", 101, 1, 1 },
                { 2, new DateTime(2026, 2, 2, 11, 30, 0, 0, DateTimeKind.Unspecified), "Здорова", 2, "Not", 103, 1, 2 },
                { 3, new DateTime(2026, 9, 8, 10, 30, 0, 0, DateTimeKind.Unspecified), "Зубной камень удален", 2, "Yes", 101, 2, 1 },
                { 4, new DateTime(2026, 9, 12, 15, 45, 0, 0, DateTimeKind.Unspecified), "Витамины прописаны", 3, "Not", 103, 1, 2 },
                { 5, new DateTime(2026, 6, 3, 14, 0, 0, 0, DateTimeKind.Unspecified), "Здоров", 4, "Not", 102, 3, 3 },
                { 6, new DateTime(2026, 7, 4, 15, 0, 0, 0, DateTimeKind.Unspecified), "Назначена диета", 5, "Not", 106, 3, 4 },
                { 7, new DateTime(2026, 9, 9, 12, 0, 0, 0, DateTimeKind.Unspecified), "Плановое УЗИ", 4, "Yes", 102, 4, 3 },
                { 8, new DateTime(2026, 9, 13, 16, 0, 0, 0, DateTimeKind.Unspecified), "Вакцинация выполнена", 6, "Not", 102, 3, 3 },
                { 9, new DateTime(2026, 6, 6, 16, 30, 0, 0, DateTimeKind.Unspecified), "Здоров", 7, "Not", 105, 5, 5 },
                { 10, new DateTime(2026, 7, 14, 10, 0, 0, 0, DateTimeKind.Unspecified), "Клюв в норме", 8, "Yes", 107, 5, 6 },
                { 11, new DateTime(2026, 8, 16, 11, 0, 0, 0, DateTimeKind.Unspecified), "Осмотр крыла", 9, "Not", 105, 5, 5 },
                { 12, new DateTime(2026, 10, 7, 13, 0, 0, 0, DateTimeKind.Unspecified), "Отрастание резцов", 10, "Not", 104, 6, 7 },
                { 13, new DateTime(2026, 10, 15, 14, 0, 0, 0, DateTimeKind.Unspecified), "Зубы в порядке", 11, "Yes", 108, 6, 8 },
                { 14, new DateTime(2026, 10, 17, 9, 30, 0, 0, DateTimeKind.Unspecified), "Здоров", 12, "Not", 104, 6, 7 },
                { 15, new DateTime(2026, 9, 5, 9, 0, 0, 0, DateTimeKind.Unspecified), "Профилактика копыт", 13, "Not", 109, 7, 9 },
                { 16, new DateTime(2026, 9, 12, 9, 0, 0, 0, DateTimeKind.Unspecified), "Профилактика копыт", 17, "Not", 109, 7, 9 },
                { 17, new DateTime(2026, 8, 9, 11, 30, 0, 0, DateTimeKind.Unspecified), "Здоров", 16, "Yes", 103, 1, 2 }
            });

        migrationBuilder.CreateIndex(
            name: "ix_appointments_pet_id",
            table: "appointments",
            column: "pet_id");

        migrationBuilder.CreateIndex(
            name: "ix_appointments_service_id",
            table: "appointments",
            column: "service_id");

        migrationBuilder.CreateIndex(
            name: "ix_appointments_vet_id",
            table: "appointments",
            column: "vet_id");

        migrationBuilder.CreateIndex(
            name: "ix_pets_breed_id",
            table: "pets",
            column: "breed_id");

        migrationBuilder.CreateIndex(
            name: "ix_pets_owner_id",
            table: "pets",
            column: "owner_id");

        migrationBuilder.CreateIndex(
            name: "ix_services_specialization_id",
            table: "services",
            column: "specialization_id");

        migrationBuilder.CreateIndex(
            name: "ix_specializations_title",
            table: "specializations",
            column: "title",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_vets_specialization_id",
            table: "vets",
            column: "specialization_id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "appointments");

        migrationBuilder.DropTable(
            name: "pets");

        migrationBuilder.DropTable(
            name: "services");

        migrationBuilder.DropTable(
            name: "vets");

        migrationBuilder.DropTable(
            name: "breeds");

        migrationBuilder.DropTable(
            name: "owners");

        migrationBuilder.DropTable(
            name: "specializations");
    }
}
