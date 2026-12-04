using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FitnessClub.Infrastructure.PostgreSql.Migrations
{
    /// <inheritdoc />
    public partial class NormalizePassportNumbers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                UPDATE "Clients" SET "PassportNumber" = btrim("PassportNumber")
                WHERE "PassportNumber" <> btrim("PassportNumber");
                UPDATE "Trainers" SET "PassportNumber" = btrim("PassportNumber")
                WHERE "PassportNumber" <> btrim("PassportNumber");
                """);

            migrationBuilder.AddCheckConstraint(
                name: "CK_Trainers_PassportNumber",
                table: "Trainers",
                sql: "length(\"PassportNumber\") > 0 AND \"PassportNumber\" = btrim(\"PassportNumber\")");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Clients_PassportNumber",
                table: "Clients",
                sql: "length(\"PassportNumber\") > 0 AND \"PassportNumber\" = btrim(\"PassportNumber\")");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_Trainers_PassportNumber",
                table: "Trainers");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Clients_PassportNumber",
                table: "Clients");
        }
    }
}
