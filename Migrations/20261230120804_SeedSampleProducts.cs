using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace InventoryManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class SeedSampleProducts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "CategoryId", "CreatedAt", "Description", "IsActive", "MinimumStock", "OpeningStock", "ProductCode", "ProductName", "PurchasePrice", "SellingPrice", "Unit" },
                values: new object[,]
                {
                    { 101, 5, new DateTime(2026, 12, 30, 0, 0, 0, 0, DateTimeKind.Utc), null, true, 0m, 100m, "FD001", "Basmati Rice 1kg", 80m, 110m, "KG" },
                    { 102, 5, new DateTime(2026, 12, 30, 0, 0, 0, 0, DateTimeKind.Utc), null, true, 0m, 50m, "FD002", "Wheat Flour 5kg", 180m, 230m, "KG" },
                    { 103, 5, new DateTime(2026, 12, 30, 0, 0, 0, 0, DateTimeKind.Utc), null, true, 0m, 100m, "FD003", "Sugar 1kg", 40m, 50m, "KG" },
                    { 104, 5, new DateTime(2026, 12, 30, 0, 0, 0, 0, DateTimeKind.Utc), null, true, 0m, 75m, "FD004", "Cooking Oil 1L", 110m, 140m, "LTR" },
                    { 105, 5, new DateTime(2026, 12, 30, 0, 0, 0, 0, DateTimeKind.Utc), null, true, 0m, 40m, "FD005", "Tea Powder 500g", 140m, 180m, "PCS" },
                    { 106, 4, new DateTime(2026, 12, 30, 0, 0, 0, 0, DateTimeKind.Utc), null, true, 0m, 30m, "AC001", "Leather Wallet", 250m, 399m, "PCS" },
                    { 107, 4, new DateTime(2026, 12, 30, 0, 0, 0, 0, DateTimeKind.Utc), null, true, 0m, 50m, "AC002", "Men's Belt", 120m, 199m, "PCS" },
                    { 108, 4, new DateTime(2026, 12, 30, 0, 0, 0, 0, DateTimeKind.Utc), null, true, 0m, 25m, "AC003", "Sunglasses", 300m, 499m, "PCS" },
                    { 109, 4, new DateTime(2026, 12, 30, 0, 0, 0, 0, DateTimeKind.Utc), null, true, 0m, 20m, "AC004", "Wrist Watch", 650m, 999m, "PCS" },
                    { 110, 4, new DateTime(2026, 12, 30, 0, 0, 0, 0, DateTimeKind.Utc), null, true, 0m, 15m, "AC005", "Backpack", 450m, 699m, "PCS" },
                    { 111, 3, new DateTime(2026, 12, 30, 0, 0, 0, 0, DateTimeKind.Utc), null, true, 0m, 50m, "CL001", "Men's T-Shirt", 180m, 299m, "PCS" },
                    { 112, 3, new DateTime(2026, 12, 30, 0, 0, 0, 0, DateTimeKind.Utc), null, true, 0m, 30m, "CL002", "Men's Jeans", 550m, 899m, "PCS" },
                    { 113, 3, new DateTime(2026, 12, 30, 0, 0, 0, 0, DateTimeKind.Utc), null, true, 0m, 25m, "CL003", "Women's Kurti", 350m, 599m, "PCS" },
                    { 114, 3, new DateTime(2026, 12, 30, 0, 0, 0, 0, DateTimeKind.Utc), null, true, 0m, 35m, "CL004", "Men's Formal Shirt", 400m, 699m, "PCS" },
                    { 115, 3, new DateTime(2026, 12, 30, 0, 0, 0, 0, DateTimeKind.Utc), null, true, 0m, 40m, "CL005", "Women's Leggings", 150m, 249m, "PCS" },
                    { 116, 2, new DateTime(2026, 12, 30, 0, 0, 0, 0, DateTimeKind.Utc), null, true, 0m, 30m, "EL001", "Wireless Mouse", 250m, 399m, "PCS" },
                    { 117, 2, new DateTime(2026, 12, 30, 0, 0, 0, 0, DateTimeKind.Utc), null, true, 0m, 25m, "EL002", "USB Keyboard", 350m, 549m, "PCS" },
                    { 118, 2, new DateTime(2026, 12, 30, 0, 0, 0, 0, DateTimeKind.Utc), null, true, 0m, 20m, "EL003", "Bluetooth Speaker", 700m, 999m, "PCS" },
                    { 119, 2, new DateTime(2026, 12, 30, 0, 0, 0, 0, DateTimeKind.Utc), null, true, 0m, 100m, "EL004", "USB Cable", 80m, 149m, "PCS" },
                    { 120, 2, new DateTime(2026, 12, 30, 0, 0, 0, 0, DateTimeKind.Utc), null, true, 0m, 75m, "EL005", "LED Bulb 9W", 60m, 99m, "PCS" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 102);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 103);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 104);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 105);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 106);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 107);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 108);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 109);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 110);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 111);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 112);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 113);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 114);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 115);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 116);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 117);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 118);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 119);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 120);
        }
    }
}
