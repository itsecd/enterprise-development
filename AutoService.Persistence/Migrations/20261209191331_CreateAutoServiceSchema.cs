using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AutoService.Persistence.Migrations;

/// <inheritdoc />
public partial class CreateAutoServiceSchema : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Clients",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                FullName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                Phone = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Clients", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Mechanics",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                PassportNumber = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                FullName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                Specialization = table.Column<int>(type: "int", nullable: false),
                Experience = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Mechanics", x => x.Id);
                table.CheckConstraint("CK_Mechanics_Experience", "[Experience] >= 0");
            });

        migrationBuilder.CreateTable(
            name: "WorkTypes",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                Category = table.Column<int>(type: "int", nullable: false),
                Cost = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false),
                Duration = table.Column<TimeSpan>(type: "time(0)", precision: 0, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_WorkTypes", x => x.Id);
                table.CheckConstraint("CK_WorkTypes_Cost", "[Cost] >= 0");
            });

        migrationBuilder.CreateTable(
            name: "Cars",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ClientId = table.Column<int>(type: "int", nullable: false),
                GovNumber = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: false),
                Brand = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                Model = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                Year = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Cars", x => x.Id);
                table.UniqueConstraint("AK_Cars_Id_ClientId", x => new { x.Id, x.ClientId });
                table.ForeignKey(
                    name: "FK_Cars_Clients_ClientId",
                    column: x => x.ClientId,
                    principalTable: "Clients",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Orders",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                CarId = table.Column<int>(type: "int", nullable: false),
                ClientId = table.Column<int>(type: "int", nullable: false),
                MechanicId = table.Column<int>(type: "int", nullable: false),
                ReceiptDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                IssueDate = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Orders", x => x.Id);
                table.CheckConstraint("CK_Orders_IssueDate", "[IssueDate] IS NULL OR [IssueDate] >= [ReceiptDate]");
                table.ForeignKey(
                    name: "FK_Orders_Cars_CarId_ClientId",
                    columns: x => new { x.CarId, x.ClientId },
                    principalTable: "Cars",
                    principalColumns: new[] { "Id", "ClientId" },
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Orders_Clients_ClientId",
                    column: x => x.ClientId,
                    principalTable: "Clients",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Orders_Mechanics_MechanicId",
                    column: x => x.MechanicId,
                    principalTable: "Mechanics",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "OrderWorkTypes",
            columns: table => new
            {
                OrderId = table.Column<int>(type: "int", nullable: false),
                WorkTypeId = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_OrderWorkTypes", x => new { x.OrderId, x.WorkTypeId });
                table.ForeignKey(
                    name: "FK_OrderWorkTypes_Orders_OrderId",
                    column: x => x.OrderId,
                    principalTable: "Orders",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_OrderWorkTypes_WorkTypes_WorkTypeId",
                    column: x => x.WorkTypeId,
                    principalTable: "WorkTypes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Cars_ClientId",
            table: "Cars",
            column: "ClientId");

        migrationBuilder.CreateIndex(
            name: "IX_Cars_GovNumber",
            table: "Cars",
            column: "GovNumber",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Mechanics_PassportNumber",
            table: "Mechanics",
            column: "PassportNumber",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Orders_CarId_ClientId",
            table: "Orders",
            columns: new[] { "CarId", "ClientId" });

        migrationBuilder.CreateIndex(
            name: "IX_Orders_ClientId",
            table: "Orders",
            column: "ClientId");

        migrationBuilder.CreateIndex(
            name: "IX_Orders_MechanicId",
            table: "Orders",
            column: "MechanicId");

        migrationBuilder.CreateIndex(
            name: "IX_Orders_ReceiptDate",
            table: "Orders",
            column: "ReceiptDate");

        migrationBuilder.CreateIndex(
            name: "IX_OrderWorkTypes_WorkTypeId",
            table: "OrderWorkTypes",
            column: "WorkTypeId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "OrderWorkTypes");

        migrationBuilder.DropTable(
            name: "Orders");

        migrationBuilder.DropTable(
            name: "WorkTypes");

        migrationBuilder.DropTable(
            name: "Cars");

        migrationBuilder.DropTable(
            name: "Mechanics");

        migrationBuilder.DropTable(
            name: "Clients");
    }
}
