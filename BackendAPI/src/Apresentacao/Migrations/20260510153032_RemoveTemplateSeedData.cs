using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Apresentacao.Migrations
{
    /// <inheritdoc />
    public partial class RemoveTemplateSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "CreatedAt", "Description", "Name", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 5, 10, 12, 36, 7, 942, DateTimeKind.Utc).AddTicks(9275), "Electronic devices and gadgets", "Electronics", null },
                    { 2, new DateTime(2026, 5, 10, 12, 36, 7, 942, DateTimeKind.Utc).AddTicks(9583), "Office and home furniture", "Furniture", null },
                    { 3, new DateTime(2026, 5, 10, 12, 36, 7, 942, DateTimeKind.Utc).AddTicks(9585), "Books and educational materials", "Books", null },
                    { 4, new DateTime(2026, 5, 10, 12, 36, 7, 942, DateTimeKind.Utc).AddTicks(9586), "Apparel and accessories", "Clothing", null }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "Category", "CreatedAt", "Name", "Price", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, "Electronics", new DateTime(2026, 5, 10, 12, 36, 7, 941, DateTimeKind.Utc).AddTicks(9408), "Laptop", 999.99m, null },
                    { 2, "Electronics", new DateTime(2026, 5, 10, 12, 36, 7, 941, DateTimeKind.Utc).AddTicks(9720), "Mouse", 29.99m, null },
                    { 3, "Electronics", new DateTime(2026, 5, 10, 12, 36, 7, 941, DateTimeKind.Utc).AddTicks(9722), "Keyboard", 79.99m, null },
                    { 4, "Electronics", new DateTime(2026, 5, 10, 12, 36, 7, 941, DateTimeKind.Utc).AddTicks(9723), "Monitor", 299.99m, null },
                    { 5, "Furniture", new DateTime(2026, 5, 10, 12, 36, 7, 941, DateTimeKind.Utc).AddTicks(9724), "Desk Chair", 199.99m, null }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedAt", "Email", "Name", "Role", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 5, 10, 12, 36, 7, 942, DateTimeKind.Utc).AddTicks(7117), "joao@example.com", "João Silva", "Admin", null },
                    { 2, new DateTime(2026, 5, 10, 12, 36, 7, 942, DateTimeKind.Utc).AddTicks(7429), "maria@example.com", "Maria Santos", "User", null },
                    { 3, new DateTime(2026, 5, 10, 12, 36, 7, 942, DateTimeKind.Utc).AddTicks(7430), "pedro@example.com", "Pedro Costa", "User", null }
                });
        }
    }
}
