using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CarWash.Infrastructure.Ef.Migrations
{
    /// <inheritdoc />
    public partial class OrderTimestampsUtc : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // У старых значений нет смещения; интерпретируем их как UTC.
            migrationBuilder.Sql("""
                ALTER TABLE "Orders" ALTER COLUMN "StartTime" TYPE timestamp with time zone
                    USING "StartTime" AT TIME ZONE 'UTC';
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                ALTER TABLE "Orders" ALTER COLUMN "StartTime" TYPE timestamp without time zone
                    USING "StartTime" AT TIME ZONE 'UTC';
                """);
        }
    }
}
