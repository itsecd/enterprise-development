using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FoodDelivery.Infrastructure.EfCore.Migrations
{
    /// <inheritdoc />
    public partial class NormalizeMySqlSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_dishes_categories_CategoryId",
                table: "dishes");

            migrationBuilder.DropForeignKey(
                name: "FK_dishes_restaurants_RestaurantId",
                table: "dishes");

            migrationBuilder.DropForeignKey(
                name: "FK_order_items_dishes_DishId",
                table: "order_items");

            migrationBuilder.DropForeignKey(
                name: "FK_order_items_orders_OrderId",
                table: "order_items");

            migrationBuilder.DropForeignKey(
                name: "FK_orders_customers_CustomerId",
                table: "orders");

            migrationBuilder.DropForeignKey(
                name: "FK_orders_restaurants_RestaurantId",
                table: "orders");

            migrationBuilder.DropIndex(
                name: "IX_order_items_DishId",
                table: "order_items");

            migrationBuilder.DropIndex(
                name: "IX_order_items_OrderId",
                table: "order_items");

            // RENAME COLUMN сохраняет тип, AUTO_INCREMENT и значения по умолчанию.
            migrationBuilder.Sql("""
                ALTER TABLE `restaurants`
                    RENAME COLUMN `Rating` TO `rating`,
                    RENAME COLUMN `Name` TO `name`,
                    RENAME COLUMN `Address` TO `address`,
                    RENAME COLUMN `Id` TO `id`,
                    RENAME COLUMN `OpeningTime` TO `opening_time`,
                    RENAME COLUMN `ClosingTime` TO `closing_time`
                """);

            migrationBuilder.Sql("""
                ALTER TABLE `orders`
                    RENAME COLUMN `Id` TO `id`,
                    RENAME COLUMN `RestaurantId` TO `restaurant_id`,
                    RENAME COLUMN `DeliveredAt` TO `delivered_at`,
                    RENAME COLUMN `CustomerId` TO `customer_id`,
                    RENAME COLUMN `CreatedAt` TO `created_at`,
                    RENAME INDEX `IX_orders_RestaurantId` TO `IX_orders_restaurant_id`,
                    RENAME INDEX `IX_orders_CustomerId` TO `IX_orders_customer_id`
                """);

            migrationBuilder.Sql("""
                ALTER TABLE `order_items`
                    RENAME COLUMN `Quantity` TO `quantity`,
                    RENAME COLUMN `Id` TO `id`,
                    RENAME COLUMN `UnitPrice` TO `unit_price`,
                    RENAME COLUMN `OrderId` TO `order_id`,
                    RENAME COLUMN `DishId` TO `dish_id`
                """);

            migrationBuilder.Sql("""
                ALTER TABLE `dishes`
                    RENAME COLUMN `Weight` TO `weight`,
                    RENAME COLUMN `Price` TO `price`,
                    RENAME COLUMN `Name` TO `name`,
                    RENAME COLUMN `Id` TO `id`,
                    RENAME COLUMN `RestaurantId` TO `restaurant_id`,
                    RENAME COLUMN `CategoryId` TO `category_id`,
                    RENAME INDEX `IX_dishes_RestaurantId` TO `IX_dishes_restaurant_id`,
                    RENAME INDEX `IX_dishes_CategoryId` TO `IX_dishes_category_id`
                """);

            migrationBuilder.Sql("""
                ALTER TABLE `customers`
                    RENAME COLUMN `Phone` TO `phone`,
                    RENAME COLUMN `Patronymic` TO `patronymic`,
                    RENAME COLUMN `Id` TO `id`,
                    RENAME COLUMN `LastName` TO `last_name`,
                    RENAME COLUMN `FirstName` TO `first_name`,
                    RENAME COLUMN `DeliveryAddress` TO `delivery_address`
                """);

            migrationBuilder.Sql("""
                ALTER TABLE `categories`
                    RENAME COLUMN `Name` TO `name`,
                    RENAME COLUMN `Id` TO `id`
                """);

            migrationBuilder.AlterColumn<decimal>(
                name: "rating",
                table: "restaurants",
                type: "decimal(3,2)",
                precision: 3,
                scale: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AddColumn<int>(
                name: "restaurant_id",
                table: "order_items",
                type: "int",
                nullable: true);

            // Заполняем ресторан для всех существующих позиций, включая добавленные через API.
            migrationBuilder.Sql("""
                UPDATE order_items AS item
                JOIN orders AS customer_order ON customer_order.id = item.order_id
                SET item.restaurant_id = customer_order.restaurant_id
                """);

            migrationBuilder.AlterColumn<int>(
                name: "restaurant_id",
                table: "order_items",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_orders_id_restaurant_id",
                table: "orders",
                columns: new[] { "id", "restaurant_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_order_items_dish_id_restaurant_id",
                table: "order_items",
                columns: new[] { "dish_id", "restaurant_id" });

            migrationBuilder.CreateIndex(
                name: "IX_order_items_order_id_restaurant_id",
                table: "order_items",
                columns: new[] { "order_id", "restaurant_id" });

            migrationBuilder.CreateIndex(
                name: "IX_dishes_id_restaurant_id",
                table: "dishes",
                columns: new[] { "id", "restaurant_id" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_dishes_categories_category_id",
                table: "dishes",
                column: "category_id",
                principalTable: "categories",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_dishes_restaurants_restaurant_id",
                table: "dishes",
                column: "restaurant_id",
                principalTable: "restaurants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_order_items_dishes_dish_id",
                table: "order_items",
                column: "dish_id",
                principalTable: "dishes",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_order_items_orders_order_id",
                table: "order_items",
                column: "order_id",
                principalTable: "orders",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_orders_customers_customer_id",
                table: "orders",
                column: "customer_id",
                principalTable: "customers",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_orders_restaurants_restaurant_id",
                table: "orders",
                column: "restaurant_id",
                principalTable: "restaurants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            // Один restaurant_id в позиции должен совпадать у заказа и блюда.
            migrationBuilder.AddForeignKey(
                name: "fk_order_items_order_restaurant",
                table: "order_items",
                columns: new[] { "order_id", "restaurant_id" },
                principalTable: "orders",
                principalColumns: new[] { "id", "restaurant_id" },
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_order_items_dish_restaurant",
                table: "order_items",
                columns: new[] { "dish_id", "restaurant_id" },
                principalTable: "dishes",
                principalColumns: new[] { "id", "restaurant_id" },
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(name: "fk_order_items_order_restaurant", table: "order_items");
            migrationBuilder.DropForeignKey(name: "fk_order_items_dish_restaurant", table: "order_items");

            migrationBuilder.DropForeignKey(
                name: "FK_dishes_categories_category_id",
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
                name: "FK_orders_customers_customer_id",
                table: "orders");

            migrationBuilder.DropForeignKey(
                name: "FK_orders_restaurants_restaurant_id",
                table: "orders");

            migrationBuilder.DropIndex(
                name: "IX_orders_id_restaurant_id",
                table: "orders");

            migrationBuilder.DropIndex(
                name: "IX_order_items_dish_id_restaurant_id",
                table: "order_items");

            migrationBuilder.DropIndex(
                name: "IX_order_items_order_id_restaurant_id",
                table: "order_items");

            migrationBuilder.DropIndex(
                name: "IX_dishes_id_restaurant_id",
                table: "dishes");

            migrationBuilder.DropColumn(
                name: "restaurant_id",
                table: "order_items");

            // RENAME COLUMN сохраняет тип, AUTO_INCREMENT и значения по умолчанию.
            migrationBuilder.Sql("""
                ALTER TABLE `restaurants`
                    RENAME COLUMN `rating` TO `Rating`,
                    RENAME COLUMN `name` TO `Name`,
                    RENAME COLUMN `address` TO `Address`,
                    RENAME COLUMN `id` TO `Id`,
                    RENAME COLUMN `opening_time` TO `OpeningTime`,
                    RENAME COLUMN `closing_time` TO `ClosingTime`
                """);

            migrationBuilder.Sql("""
                ALTER TABLE `orders`
                    RENAME COLUMN `id` TO `Id`,
                    RENAME COLUMN `restaurant_id` TO `RestaurantId`,
                    RENAME COLUMN `delivered_at` TO `DeliveredAt`,
                    RENAME COLUMN `customer_id` TO `CustomerId`,
                    RENAME COLUMN `created_at` TO `CreatedAt`,
                    RENAME INDEX `IX_orders_restaurant_id` TO `IX_orders_RestaurantId`,
                    RENAME INDEX `IX_orders_customer_id` TO `IX_orders_CustomerId`
                """);

            migrationBuilder.Sql("""
                ALTER TABLE `order_items`
                    RENAME COLUMN `quantity` TO `Quantity`,
                    RENAME COLUMN `id` TO `Id`,
                    RENAME COLUMN `unit_price` TO `UnitPrice`,
                    RENAME COLUMN `order_id` TO `OrderId`,
                    RENAME COLUMN `dish_id` TO `DishId`
                """);

            migrationBuilder.Sql("""
                ALTER TABLE `dishes`
                    RENAME COLUMN `weight` TO `Weight`,
                    RENAME COLUMN `price` TO `Price`,
                    RENAME COLUMN `name` TO `Name`,
                    RENAME COLUMN `id` TO `Id`,
                    RENAME COLUMN `restaurant_id` TO `RestaurantId`,
                    RENAME COLUMN `category_id` TO `CategoryId`,
                    RENAME INDEX `IX_dishes_restaurant_id` TO `IX_dishes_RestaurantId`,
                    RENAME INDEX `IX_dishes_category_id` TO `IX_dishes_CategoryId`
                """);

            migrationBuilder.Sql("""
                ALTER TABLE `customers`
                    RENAME COLUMN `phone` TO `Phone`,
                    RENAME COLUMN `patronymic` TO `Patronymic`,
                    RENAME COLUMN `id` TO `Id`,
                    RENAME COLUMN `last_name` TO `LastName`,
                    RENAME COLUMN `first_name` TO `FirstName`,
                    RENAME COLUMN `delivery_address` TO `DeliveryAddress`
                """);

            migrationBuilder.Sql("""
                ALTER TABLE `categories`
                    RENAME COLUMN `name` TO `Name`,
                    RENAME COLUMN `id` TO `Id`
                """);

            migrationBuilder.AlterColumn<decimal>(
                name: "Rating",
                table: "restaurants",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(3,2)",
                oldPrecision: 3,
                oldScale: 2);

            migrationBuilder.CreateIndex(
                name: "IX_order_items_DishId",
                table: "order_items",
                column: "DishId");

            migrationBuilder.CreateIndex(
                name: "IX_order_items_OrderId",
                table: "order_items",
                column: "OrderId");

            migrationBuilder.AddForeignKey(
                name: "FK_dishes_categories_CategoryId",
                table: "dishes",
                column: "CategoryId",
                principalTable: "categories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_dishes_restaurants_RestaurantId",
                table: "dishes",
                column: "RestaurantId",
                principalTable: "restaurants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_order_items_dishes_DishId",
                table: "order_items",
                column: "DishId",
                principalTable: "dishes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_order_items_orders_OrderId",
                table: "order_items",
                column: "OrderId",
                principalTable: "orders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_orders_customers_CustomerId",
                table: "orders",
                column: "CustomerId",
                principalTable: "customers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_orders_restaurants_RestaurantId",
                table: "orders",
                column: "RestaurantId",
                principalTable: "restaurants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
