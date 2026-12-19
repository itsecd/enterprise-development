using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodDelivery.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UseSnakeCaseNames : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Dishes_Categories_CategoryId",
                table: "Dishes");

            migrationBuilder.DropForeignKey(
                name: "FK_Dishes_Restaurants_RestaurantId",
                table: "Dishes");

            migrationBuilder.DropForeignKey(
                name: "FK_OrderItems_Dishes_DishId",
                table: "OrderItems");

            migrationBuilder.DropForeignKey(
                name: "FK_OrderItems_Orders_OrderId",
                table: "OrderItems");

            migrationBuilder.DropForeignKey(
                name: "FK_Orders_Clients_ClientId",
                table: "Orders");

            migrationBuilder.DropForeignKey(
                name: "FK_Orders_Restaurants_RestaurantId",
                table: "Orders");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Restaurants",
                table: "Restaurants");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Orders",
                table: "Orders");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Dishes",
                table: "Dishes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Clients",
                table: "Clients");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Categories",
                table: "Categories");

            migrationBuilder.DropPrimaryKey(
                name: "PK_OrderItems",
                table: "OrderItems");

            migrationBuilder.RenameTable(
                name: "Restaurants",
                newName: "restaurants");

            migrationBuilder.RenameTable(
                name: "Orders",
                newName: "orders");

            migrationBuilder.RenameTable(
                name: "Dishes",
                newName: "dishes");

            migrationBuilder.RenameTable(
                name: "Clients",
                newName: "clients");

            migrationBuilder.RenameTable(
                name: "Categories",
                newName: "categories");

            migrationBuilder.RenameTable(
                name: "OrderItems",
                newName: "order_items");

            migrationBuilder.RenameColumn(
                name: "Rating",
                table: "restaurants",
                newName: "rating");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "restaurants",
                newName: "name");

            migrationBuilder.RenameColumn(
                name: "Address",
                table: "restaurants",
                newName: "address");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "restaurants",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "OpeningTime",
                table: "restaurants",
                newName: "opening_time");

            migrationBuilder.RenameColumn(
                name: "ClosingTime",
                table: "restaurants",
                newName: "closing_time");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "orders",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "TotalAmount",
                table: "orders",
                newName: "total_amount");

            migrationBuilder.RenameColumn(
                name: "RestaurantId",
                table: "orders",
                newName: "restaurant_id");

            migrationBuilder.RenameColumn(
                name: "DeliveredAt",
                table: "orders",
                newName: "delivered_at");

            migrationBuilder.RenameColumn(
                name: "CreatedAt",
                table: "orders",
                newName: "created_at");

            migrationBuilder.RenameColumn(
                name: "ClientId",
                table: "orders",
                newName: "client_id");

            migrationBuilder.RenameIndex(
                name: "IX_Orders_RestaurantId",
                table: "orders",
                newName: "ix_orders_restaurant_id");

            migrationBuilder.RenameIndex(
                name: "IX_Orders_ClientId",
                table: "orders",
                newName: "ix_orders_client_id");

            migrationBuilder.RenameColumn(
                name: "Weight",
                table: "dishes",
                newName: "weight");

            migrationBuilder.RenameColumn(
                name: "Price",
                table: "dishes",
                newName: "price");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "dishes",
                newName: "name");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "dishes",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "RestaurantId",
                table: "dishes",
                newName: "restaurant_id");

            migrationBuilder.RenameColumn(
                name: "CategoryId",
                table: "dishes",
                newName: "category_id");

            migrationBuilder.RenameIndex(
                name: "IX_Dishes_RestaurantId",
                table: "dishes",
                newName: "ix_dishes_restaurant_id");

            migrationBuilder.RenameIndex(
                name: "IX_Dishes_CategoryId",
                table: "dishes",
                newName: "ix_dishes_category_id");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "clients",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "PhoneNumber",
                table: "clients",
                newName: "phone_number");

            migrationBuilder.RenameColumn(
                name: "FullName",
                table: "clients",
                newName: "full_name");

            migrationBuilder.RenameColumn(
                name: "DeliveryAddress",
                table: "clients",
                newName: "delivery_address");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "categories",
                newName: "name");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "categories",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "Quantity",
                table: "order_items",
                newName: "quantity");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "order_items",
                newName: "id");

            migrationBuilder.RenameColumn(
                name: "UnitPrice",
                table: "order_items",
                newName: "unit_price");

            migrationBuilder.RenameColumn(
                name: "OrderId",
                table: "order_items",
                newName: "order_id");

            migrationBuilder.RenameColumn(
                name: "DishId",
                table: "order_items",
                newName: "dish_id");

            migrationBuilder.RenameIndex(
                name: "IX_OrderItems_OrderId",
                table: "order_items",
                newName: "ix_order_items_order_id");

            migrationBuilder.RenameIndex(
                name: "IX_OrderItems_DishId",
                table: "order_items",
                newName: "ix_order_items_dish_id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_restaurants",
                table: "restaurants",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_orders",
                table: "orders",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_dishes",
                table: "dishes",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_clients",
                table: "clients",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_categories",
                table: "categories",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_order_items",
                table: "order_items",
                column: "id");

            migrationBuilder.AddForeignKey(
                name: "fk_dishes_categories_category_id",
                table: "dishes",
                column: "category_id",
                principalTable: "categories",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "fk_dishes_restaurants_restaurant_id",
                table: "dishes",
                column: "restaurant_id",
                principalTable: "restaurants",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "fk_order_items_dishes_dish_id",
                table: "order_items",
                column: "dish_id",
                principalTable: "dishes",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "fk_order_items_orders_order_id",
                table: "order_items",
                column: "order_id",
                principalTable: "orders",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "fk_orders_clients_client_id",
                table: "orders",
                column: "client_id",
                principalTable: "clients",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "fk_orders_restaurants_restaurant_id",
                table: "orders",
                column: "restaurant_id",
                principalTable: "restaurants",
                principalColumn: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_dishes_categories_category_id",
                table: "dishes");

            migrationBuilder.DropForeignKey(
                name: "fk_dishes_restaurants_restaurant_id",
                table: "dishes");

            migrationBuilder.DropForeignKey(
                name: "fk_order_items_dishes_dish_id",
                table: "order_items");

            migrationBuilder.DropForeignKey(
                name: "fk_order_items_orders_order_id",
                table: "order_items");

            migrationBuilder.DropForeignKey(
                name: "fk_orders_clients_client_id",
                table: "orders");

            migrationBuilder.DropForeignKey(
                name: "fk_orders_restaurants_restaurant_id",
                table: "orders");

            migrationBuilder.DropPrimaryKey(
                name: "pk_restaurants",
                table: "restaurants");

            migrationBuilder.DropPrimaryKey(
                name: "pk_orders",
                table: "orders");

            migrationBuilder.DropPrimaryKey(
                name: "pk_dishes",
                table: "dishes");

            migrationBuilder.DropPrimaryKey(
                name: "pk_clients",
                table: "clients");

            migrationBuilder.DropPrimaryKey(
                name: "pk_categories",
                table: "categories");

            migrationBuilder.DropPrimaryKey(
                name: "pk_order_items",
                table: "order_items");

            migrationBuilder.RenameTable(
                name: "restaurants",
                newName: "Restaurants");

            migrationBuilder.RenameTable(
                name: "orders",
                newName: "Orders");

            migrationBuilder.RenameTable(
                name: "dishes",
                newName: "Dishes");

            migrationBuilder.RenameTable(
                name: "clients",
                newName: "Clients");

            migrationBuilder.RenameTable(
                name: "categories",
                newName: "Categories");

            migrationBuilder.RenameTable(
                name: "order_items",
                newName: "OrderItems");

            migrationBuilder.RenameColumn(
                name: "rating",
                table: "Restaurants",
                newName: "Rating");

            migrationBuilder.RenameColumn(
                name: "name",
                table: "Restaurants",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "address",
                table: "Restaurants",
                newName: "Address");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Restaurants",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "opening_time",
                table: "Restaurants",
                newName: "OpeningTime");

            migrationBuilder.RenameColumn(
                name: "closing_time",
                table: "Restaurants",
                newName: "ClosingTime");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Orders",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "total_amount",
                table: "Orders",
                newName: "TotalAmount");

            migrationBuilder.RenameColumn(
                name: "restaurant_id",
                table: "Orders",
                newName: "RestaurantId");

            migrationBuilder.RenameColumn(
                name: "delivered_at",
                table: "Orders",
                newName: "DeliveredAt");

            migrationBuilder.RenameColumn(
                name: "created_at",
                table: "Orders",
                newName: "CreatedAt");

            migrationBuilder.RenameColumn(
                name: "client_id",
                table: "Orders",
                newName: "ClientId");

            migrationBuilder.RenameIndex(
                name: "ix_orders_restaurant_id",
                table: "Orders",
                newName: "IX_Orders_RestaurantId");

            migrationBuilder.RenameIndex(
                name: "ix_orders_client_id",
                table: "Orders",
                newName: "IX_Orders_ClientId");

            migrationBuilder.RenameColumn(
                name: "weight",
                table: "Dishes",
                newName: "Weight");

            migrationBuilder.RenameColumn(
                name: "price",
                table: "Dishes",
                newName: "Price");

            migrationBuilder.RenameColumn(
                name: "name",
                table: "Dishes",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Dishes",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "restaurant_id",
                table: "Dishes",
                newName: "RestaurantId");

            migrationBuilder.RenameColumn(
                name: "category_id",
                table: "Dishes",
                newName: "CategoryId");

            migrationBuilder.RenameIndex(
                name: "ix_dishes_restaurant_id",
                table: "Dishes",
                newName: "IX_Dishes_RestaurantId");

            migrationBuilder.RenameIndex(
                name: "ix_dishes_category_id",
                table: "Dishes",
                newName: "IX_Dishes_CategoryId");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Clients",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "phone_number",
                table: "Clients",
                newName: "PhoneNumber");

            migrationBuilder.RenameColumn(
                name: "full_name",
                table: "Clients",
                newName: "FullName");

            migrationBuilder.RenameColumn(
                name: "delivery_address",
                table: "Clients",
                newName: "DeliveryAddress");

            migrationBuilder.RenameColumn(
                name: "name",
                table: "Categories",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "Categories",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "quantity",
                table: "OrderItems",
                newName: "Quantity");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "OrderItems",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "unit_price",
                table: "OrderItems",
                newName: "UnitPrice");

            migrationBuilder.RenameColumn(
                name: "order_id",
                table: "OrderItems",
                newName: "OrderId");

            migrationBuilder.RenameColumn(
                name: "dish_id",
                table: "OrderItems",
                newName: "DishId");

            migrationBuilder.RenameIndex(
                name: "ix_order_items_order_id",
                table: "OrderItems",
                newName: "IX_OrderItems_OrderId");

            migrationBuilder.RenameIndex(
                name: "ix_order_items_dish_id",
                table: "OrderItems",
                newName: "IX_OrderItems_DishId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Restaurants",
                table: "Restaurants",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Orders",
                table: "Orders",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Dishes",
                table: "Dishes",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Clients",
                table: "Clients",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Categories",
                table: "Categories",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_OrderItems",
                table: "OrderItems",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Dishes_Categories_CategoryId",
                table: "Dishes",
                column: "CategoryId",
                principalTable: "Categories",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Dishes_Restaurants_RestaurantId",
                table: "Dishes",
                column: "RestaurantId",
                principalTable: "Restaurants",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_OrderItems_Dishes_DishId",
                table: "OrderItems",
                column: "DishId",
                principalTable: "Dishes",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_OrderItems_Orders_OrderId",
                table: "OrderItems",
                column: "OrderId",
                principalTable: "Orders",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_Clients_ClientId",
                table: "Orders",
                column: "ClientId",
                principalTable: "Clients",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_Restaurants_RestaurantId",
                table: "Orders",
                column: "RestaurantId",
                principalTable: "Restaurants",
                principalColumn: "Id");
        }
    }
}
