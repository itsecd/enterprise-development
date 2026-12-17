using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HotelSystem.Infrastructure.EfCore.Migrations
{
    /// <inheritdoc />
    public partial class AddSnakeCaseNaming : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_Clients_ClientId",
                table: "Bookings");

            migrationBuilder.DropForeignKey(
                name: "FK_Bookings_Rooms_RoomId",
                table: "Bookings");

            migrationBuilder.DropForeignKey(
                name: "FK_Rooms_RoomTypes_RoomTypeId",
                table: "Rooms");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Rooms",
                table: "Rooms");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Clients",
                table: "Clients");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Bookings",
                table: "Bookings");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RoomTypes",
                table: "RoomTypes");

            migrationBuilder.RenameTable(
                name: "Rooms",
                newName: "rooms");

            migrationBuilder.RenameTable(
                name: "Clients",
                newName: "clients");

            migrationBuilder.RenameTable(
                name: "Bookings",
                newName: "bookings");

            migrationBuilder.RenameTable(
                name: "RoomTypes",
                newName: "room_types");

            migrationBuilder.RenameColumn(
                name: "Floor",
                table: "rooms",
                newName: "floor");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "rooms",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "RoomTypeId",
                table: "rooms",
                newName: "room_type_id");

            migrationBuilder.RenameColumn(
                name: "RoomNumber",
                table: "rooms",
                newName: "room_number");

            migrationBuilder.RenameColumn(
                name: "HasBalcony",
                table: "rooms",
                newName: "has_balcony");

            migrationBuilder.RenameIndex(
                name: "IX_Rooms_RoomTypeId",
                table: "rooms",
                newName: "ix_rooms_room_type_id");

            migrationBuilder.RenameColumn(
                name: "Patronymic",
                table: "clients",
                newName: "patronymic");

            migrationBuilder.RenameColumn(
                name: "Citizenship",
                table: "clients",
                newName: "citizenship");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "clients",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "PassportNumber",
                table: "clients",
                newName: "passport_number");

            migrationBuilder.RenameColumn(
                name: "LastName",
                table: "clients",
                newName: "last_name");

            migrationBuilder.RenameColumn(
                name: "FirstName",
                table: "clients",
                newName: "first_name");

            migrationBuilder.RenameColumn(
                name: "BirthDate",
                table: "clients",
                newName: "birth_date");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "bookings",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "RoomId",
                table: "bookings",
                newName: "room_id");

            migrationBuilder.RenameColumn(
                name: "NumberOfDays",
                table: "bookings",
                newName: "number_of_days");

            migrationBuilder.RenameColumn(
                name: "ClientId",
                table: "bookings",
                newName: "client_id");

            migrationBuilder.RenameColumn(
                name: "CheckInDate",
                table: "bookings",
                newName: "check_in_date");

            migrationBuilder.RenameIndex(
                name: "IX_Bookings_RoomId",
                table: "bookings",
                newName: "ix_bookings_room_id");

            migrationBuilder.RenameIndex(
                name: "IX_Bookings_ClientId",
                table: "bookings",
                newName: "ix_bookings_client_id");

            migrationBuilder.RenameColumn(
                name: "Category",
                table: "room_types",
                newName: "category");

            migrationBuilder.RenameColumn(
                name: "Area",
                table: "room_types",
                newName: "area");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "room_types",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "PricePerDay",
                table: "room_types",
                newName: "price_per_day");

            migrationBuilder.RenameColumn(
                name: "HasBathOrShower",
                table: "room_types",
                newName: "has_bath_or_shower");

            migrationBuilder.RenameColumn(
                name: "BedCount",
                table: "room_types",
                newName: "bed_count");

            migrationBuilder.AddPrimaryKey(
                name: "pk_rooms",
                table: "rooms",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_clients",
                table: "clients",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_bookings",
                table: "bookings",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_room_types",
                table: "room_types",
                column: "id");

            migrationBuilder.AddForeignKey(
                name: "fk_bookings_clients_client_id",
                table: "bookings",
                column: "client_id",
                principalTable: "clients",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_bookings_rooms_room_id",
                table: "bookings",
                column: "room_id",
                principalTable: "rooms",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_rooms_room_types_room_type_id",
                table: "rooms",
                column: "room_type_id",
                principalTable: "room_types",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_bookings_clients_client_id",
                table: "bookings");

            migrationBuilder.DropForeignKey(
                name: "fk_bookings_rooms_room_id",
                table: "bookings");

            migrationBuilder.DropForeignKey(
                name: "fk_rooms_room_types_room_type_id",
                table: "rooms");

            migrationBuilder.DropPrimaryKey(
                name: "pk_rooms",
                table: "rooms");

            migrationBuilder.DropPrimaryKey(
                name: "pk_clients",
                table: "clients");

            migrationBuilder.DropPrimaryKey(
                name: "pk_bookings",
                table: "bookings");

            migrationBuilder.DropPrimaryKey(
                name: "pk_room_types",
                table: "room_types");

            migrationBuilder.RenameTable(
                name: "rooms",
                newName: "Rooms");

            migrationBuilder.RenameTable(
                name: "clients",
                newName: "Clients");

            migrationBuilder.RenameTable(
                name: "bookings",
                newName: "Bookings");

            migrationBuilder.RenameTable(
                name: "room_types",
                newName: "RoomTypes");

            migrationBuilder.RenameColumn(
                name: "floor",
                table: "Rooms",
                newName: "Floor");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Rooms",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "room_type_id",
                table: "Rooms",
                newName: "RoomTypeId");

            migrationBuilder.RenameColumn(
                name: "room_number",
                table: "Rooms",
                newName: "RoomNumber");

            migrationBuilder.RenameColumn(
                name: "has_balcony",
                table: "Rooms",
                newName: "HasBalcony");

            migrationBuilder.RenameIndex(
                name: "ix_rooms_room_type_id",
                table: "Rooms",
                newName: "IX_Rooms_RoomTypeId");

            migrationBuilder.RenameColumn(
                name: "patronymic",
                table: "Clients",
                newName: "Patronymic");

            migrationBuilder.RenameColumn(
                name: "citizenship",
                table: "Clients",
                newName: "Citizenship");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Clients",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "passport_number",
                table: "Clients",
                newName: "PassportNumber");

            migrationBuilder.RenameColumn(
                name: "last_name",
                table: "Clients",
                newName: "LastName");

            migrationBuilder.RenameColumn(
                name: "first_name",
                table: "Clients",
                newName: "FirstName");

            migrationBuilder.RenameColumn(
                name: "birth_date",
                table: "Clients",
                newName: "BirthDate");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Bookings",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "room_id",
                table: "Bookings",
                newName: "RoomId");

            migrationBuilder.RenameColumn(
                name: "number_of_days",
                table: "Bookings",
                newName: "NumberOfDays");

            migrationBuilder.RenameColumn(
                name: "client_id",
                table: "Bookings",
                newName: "ClientId");

            migrationBuilder.RenameColumn(
                name: "check_in_date",
                table: "Bookings",
                newName: "CheckInDate");

            migrationBuilder.RenameIndex(
                name: "ix_bookings_room_id",
                table: "Bookings",
                newName: "IX_Bookings_RoomId");

            migrationBuilder.RenameIndex(
                name: "ix_bookings_client_id",
                table: "Bookings",
                newName: "IX_Bookings_ClientId");

            migrationBuilder.RenameColumn(
                name: "category",
                table: "RoomTypes",
                newName: "Category");

            migrationBuilder.RenameColumn(
                name: "area",
                table: "RoomTypes",
                newName: "Area");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "RoomTypes",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "price_per_day",
                table: "RoomTypes",
                newName: "PricePerDay");

            migrationBuilder.RenameColumn(
                name: "has_bath_or_shower",
                table: "RoomTypes",
                newName: "HasBathOrShower");

            migrationBuilder.RenameColumn(
                name: "bed_count",
                table: "RoomTypes",
                newName: "BedCount");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Rooms",
                table: "Rooms",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Clients",
                table: "Clients",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Bookings",
                table: "Bookings",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_RoomTypes",
                table: "RoomTypes",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_Clients_ClientId",
                table: "Bookings",
                column: "ClientId",
                principalTable: "Clients",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Bookings_Rooms_RoomId",
                table: "Bookings",
                column: "RoomId",
                principalTable: "Rooms",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Rooms_RoomTypes_RoomTypeId",
                table: "Rooms",
                column: "RoomTypeId",
                principalTable: "RoomTypes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
