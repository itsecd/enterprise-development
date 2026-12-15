using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EnterpriseDevelopment.Infrastructure.EFCore.Migrations
{
    /// <inheritdoc />
    public partial class UseSnakeCase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Dishes_DishCategories_CategoryId",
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
                name: "PK_OrderItems",
                table: "OrderItems");

            migrationBuilder.DropPrimaryKey(
                name: "PK_DishCategories",
                table: "DishCategories");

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
                name: "OrderItems",
                newName: "order_items");

            migrationBuilder.RenameTable(
                name: "DishCategories",
                newName: "dish_categories");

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
                newName: "IX_orders_restaurant_id");

            migrationBuilder.RenameIndex(
                name: "IX_Orders_ClientId",
                table: "orders",
                newName: "IX_orders_client_id");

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
                newName: "IX_dishes_restaurant_id");

            migrationBuilder.RenameIndex(
                name: "IX_Dishes_CategoryId",
                table: "dishes",
                newName: "IX_dishes_category_id");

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
                name: "Quantity",
                table: "order_items",
                newName: "quantity");

            migrationBuilder.RenameColumn(
                name: "DishId",
                table: "order_items",
                newName: "dish_id");

            migrationBuilder.RenameColumn(
                name: "OrderId",
                table: "order_items",
                newName: "order_id");

            migrationBuilder.RenameIndex(
                name: "IX_OrderItems_DishId",
                table: "order_items",
                newName: "IX_order_items_dish_id");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "dish_categories",
                newName: "name");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "dish_categories",
                newName: "id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_restaurants",
                table: "restaurants",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_orders",
                table: "orders",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_dishes",
                table: "dishes",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_clients",
                table: "clients",
                column: "id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_order_items",
                table: "order_items",
                columns: new[] { "order_id", "dish_id" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_dish_categories",
                table: "dish_categories",
                column: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_dishes_dish_categories_category_id",
                table: "dishes",
                column: "category_id",
                principalTable: "dish_categories",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_dishes_restaurants_restaurant_id",
                table: "dishes",
                column: "restaurant_id",
                principalTable: "restaurants",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_order_items_dishes_dish_id",
                table: "order_items",
                column: "dish_id",
                principalTable: "dishes",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_order_items_orders_order_id",
                table: "order_items",
                column: "order_id",
                principalTable: "orders",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_orders_clients_client_id",
                table: "orders",
                column: "client_id",
                principalTable: "clients",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_orders_restaurants_restaurant_id",
                table: "orders",
                column: "restaurant_id",
                principalTable: "restaurants",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_dishes_dish_categories_category_id",
                table: "dishes");

            migrationBuilder.DropForeignKey(
                name: "FK_dishes_restaurants_restaurant_id",
                table: "dishes");

            migrationBuilder.DropForeignKey(
                name: "FK_order_items_dishes_dish_id",
                table: "order_items");

            migrationBuilder.DropForeignKey(
                name: "FK_order_items_orders_order_id",
                table: "order_items");

            migrationBuilder.DropForeignKey(
                name: "FK_orders_clients_client_id",
                table: "orders");

            migrationBuilder.DropForeignKey(
                name: "FK_orders_restaurants_restaurant_id",
                table: "orders");

            migrationBuilder.DropPrimaryKey(
                name: "PK_restaurants",
                table: "restaurants");

            migrationBuilder.DropPrimaryKey(
                name: "PK_orders",
                table: "orders");

            migrationBuilder.DropPrimaryKey(
                name: "PK_dishes",
                table: "dishes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_clients",
                table: "clients");

            migrationBuilder.DropPrimaryKey(
                name: "PK_order_items",
                table: "order_items");

            migrationBuilder.DropPrimaryKey(
                name: "PK_dish_categories",
                table: "dish_categories");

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
                name: "order_items",
                newName: "OrderItems");

            migrationBuilder.RenameTable(
                name: "dish_categories",
                newName: "DishCategories");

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
                name: "IX_orders_restaurant_id",
                table: "Orders",
                newName: "IX_Orders_RestaurantId");

            migrationBuilder.RenameIndex(
                name: "IX_orders_client_id",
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
                name: "IX_dishes_restaurant_id",
                table: "Dishes",
                newName: "IX_Dishes_RestaurantId");

            migrationBuilder.RenameIndex(
                name: "IX_dishes_category_id",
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
                name: "quantity",
                table: "OrderItems",
                newName: "Quantity");

            migrationBuilder.RenameColumn(
                name: "dish_id",
                table: "OrderItems",
                newName: "DishId");

            migrationBuilder.RenameColumn(
                name: "order_id",
                table: "OrderItems",
                newName: "OrderId");

            migrationBuilder.RenameIndex(
                name: "IX_order_items_dish_id",
                table: "OrderItems",
                newName: "IX_OrderItems_DishId");

            migrationBuilder.RenameColumn(
                name: "name",
                table: "DishCategories",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "id",
                table: "DishCategories",
                newName: "Id");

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
                name: "PK_OrderItems",
                table: "OrderItems",
                columns: new[] { "OrderId", "DishId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_DishCategories",
                table: "DishCategories",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Dishes_DishCategories_CategoryId",
                table: "Dishes",
                column: "CategoryId",
                principalTable: "DishCategories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Dishes_Restaurants_RestaurantId",
                table: "Dishes",
                column: "RestaurantId",
                principalTable: "Restaurants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_OrderItems_Dishes_DishId",
                table: "OrderItems",
                column: "DishId",
                principalTable: "Dishes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_OrderItems_Orders_OrderId",
                table: "OrderItems",
                column: "OrderId",
                principalTable: "Orders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_Clients_ClientId",
                table: "Orders",
                column: "ClientId",
                principalTable: "Clients",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Orders_Restaurants_RestaurantId",
                table: "Orders",
                column: "RestaurantId",
                principalTable: "Restaurants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
