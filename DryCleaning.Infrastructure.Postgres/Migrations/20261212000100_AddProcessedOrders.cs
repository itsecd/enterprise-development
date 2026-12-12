using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace DryCleaning.Infrastructure.Postgres.Migrations;

/// <summary>Журнал успешно обработанных сообщений генератора.</summary>
[DbContext(typeof(DryCleaningDbContext))]
[Migration("20261212000100_AddProcessedOrders")]
public sealed class AddProcessedOrders : Migration
{
    /// <inheritdoc/>
    protected override void Up(MigrationBuilder migrationBuilder) =>
        migrationBuilder.Sql("CREATE TABLE processed_order_messages (id uuid PRIMARY KEY)");

    /// <inheritdoc/>
    protected override void Down(MigrationBuilder migrationBuilder) =>
        migrationBuilder.Sql("DROP TABLE processed_order_messages");
}
