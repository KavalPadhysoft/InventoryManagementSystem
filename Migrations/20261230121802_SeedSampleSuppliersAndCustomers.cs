using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace InventoryManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class SeedSampleSuppliersAndCustomers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "Address", "AlternateMobileNumber", "City", "ContactPerson", "CreatedAt", "CreditLimit", "CustomerCode", "CustomerName", "Email", "GSTNumber", "IsActive", "MobileNumber", "OpeningBalance", "Pincode", "State" },
                values: new object[,]
                {
                    { 101, "14, Maninagar Main Road", null, "Ahmedabad", "Ramesh Patel", new DateTime(2026, 12, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10000m, "CUS001", "Patel General Store", "patelstore@example.com", null, true, "9876501234", 1500m, "380001", "Gujarat" },
                    { 102, "88, Adajan Gam Road", null, "Surat", "Hitesh Shah", new DateTime(2026, 12, 30, 0, 0, 0, 0, DateTimeKind.Utc), 15000m, "CUS002", "Shreeji Supermarket", "shreeji@example.com", null, true, "8765401234", 2000m, "395003", "Gujarat" },
                    { 103, "5, Fatehgunj Circle", null, "Vadodara", "Deepak Mehta", new DateTime(2026, 12, 30, 0, 0, 0, 0, DateTimeKind.Utc), 8000m, "CUS003", "Krishna Provision Store", "krishna@example.com", null, true, "7654301234", 0m, "390001", "Gujarat" },
                    { 104, "302, Satellite Road Plaza", null, "Ahmedabad", "Chirag Shah", new DateTime(2026, 12, 30, 0, 0, 0, 0, DateTimeKind.Utc), 12000m, "CUS004", "Royal Fashion Store", "royalstore@example.com", null, true, "6543201234", 500m, "380015", "Gujarat" },
                    { 105, "19, Dharmendra Road", null, "Rajkot", "Paresh Patel", new DateTime(2026, 12, 30, 0, 0, 0, 0, DateTimeKind.Utc), 20000m, "CUS005", "Modern Clothing House", "modern@example.com", null, true, "9876501235", 3000m, "360001", "Gujarat" },
                    { 106, "41, Law Garden Avenue", null, "Ahmedabad", "Nitin Mehta", new DateTime(2026, 12, 30, 0, 0, 0, 0, DateTimeKind.Utc), 10000m, "CUS006", "City Garments", "citygarments@example.com", null, true, "8765401235", 0m, "380009", "Gujarat" },
                    { 107, "72, Ghod Dod Road", null, "Surat", "Jignesh Patel", new DateTime(2026, 12, 30, 0, 0, 0, 0, DateTimeKind.Utc), 15000m, "CUS007", "Fashion Avenue", "fashionavenue@example.com", null, true, "7654301235", 1000m, "395007", "Gujarat" },
                    { 108, "11, Ellisbridge Tech Mall", null, "Ahmedabad", "Akash Shah", new DateTime(2026, 12, 30, 0, 0, 0, 0, DateTimeKind.Utc), 25000m, "CUS008", "Smart Tech Store", "smarttech@example.com", null, true, "6543201235", 5000m, "380006", "Gujarat" },
                    { 109, "29, Sector 21 Market", null, "Gandhinagar", "Bhavesh Desai", new DateTime(2026, 12, 30, 0, 0, 0, 0, DateTimeKind.Utc), 12000m, "CUS009", "Digital Point", "digitalpoint@example.com", null, true, "9876501236", 0m, "382010", "Gujarat" },
                    { 110, "63, Gotri Main Road", null, "Vadodara", "Karan Joshi", new DateTime(2026, 12, 30, 0, 0, 0, 0, DateTimeKind.Utc), 18000m, "CUS010", "Tech World Store", "techworld@example.com", null, true, "8765401236", 2500m, "390007", "Gujarat" }
                });

            migrationBuilder.InsertData(
                table: "Suppliers",
                columns: new[] { "SupplierId", "Address", "AlternateMobileNumber", "City", "ContactPerson", "CreatedAt", "Email", "GSTNumber", "IsActive", "MobileNumber", "OpeningBalance", "Pincode", "State", "SupplierCode", "SupplierName" },
                values: new object[,]
                {
                    { 101, "12, APMC Market, Naroda", null, "Ahmedabad", "Rajesh Patel", new DateTime(2026, 12, 30, 0, 0, 0, 0, DateTimeKind.Utc), "ganesh@example.com", null, true, "9876543210", 5000m, "380001", "Gujarat", "SUP001", "Shree Ganesh Food Traders" },
                    { 102, "45, Grain Market, Varachha Road", null, "Surat", "Amit Shah", new DateTime(2026, 12, 30, 0, 0, 0, 0, DateTimeKind.Utc), "agro@example.com", null, true, "8765432109", 2500m, "395003", "Gujarat", "SUP002", "Gujarat Agro Suppliers" },
                    { 103, "8, Alkapuri Commercial Complex", null, "Vadodara", "Kunal Mehta", new DateTime(2026, 12, 30, 0, 0, 0, 0, DateTimeKind.Utc), "freshmart@example.com", null, true, "7654321098", 0m, "390001", "Gujarat", "SUP003", "Fresh Mart Distributors" },
                    { 104, "204, CG Road Shopping Centre", null, "Ahmedabad", "Jayesh Shah", new DateTime(2026, 12, 30, 0, 0, 0, 0, DateTimeKind.Utc), "royal@example.com", null, true, "6543210987", 1500m, "380015", "Gujarat", "SUP004", "Royal Accessories Hub" },
                    { 105, "31, Yagnik Road Market", null, "Rajkot", "Hardik Patel", new DateTime(2026, 12, 30, 0, 0, 0, 0, DateTimeKind.Utc), "fashion@example.com", null, true, "9876543211", 3000m, "360001", "Gujarat", "SUP005", "Fashion Point Wholesale" },
                    { 106, "17, Navrangpura Textile Hub", null, "Ahmedabad", "Rahul Mehta", new DateTime(2026, 12, 30, 0, 0, 0, 0, DateTimeKind.Utc), "styleworld@example.com", null, true, "8765432110", 2000m, "380009", "Gujarat", "SUP006", "Style World Garments" },
                    { 107, "105, Ring Road Textile Market", null, "Surat", "Nilesh Patel", new DateTime(2026, 12, 30, 0, 0, 0, 0, DateTimeKind.Utc), "shivam@example.com", null, true, "7654321099", 0m, "395007", "Gujarat", "SUP007", "Shivam Textile Traders" },
                    { 108, "9, Relief Road Electronics Plaza", null, "Ahmedabad", "Dhruv Shah", new DateTime(2026, 12, 30, 0, 0, 0, 0, DateTimeKind.Utc), "prime@example.com", null, true, "6543210988", 4500m, "380006", "Gujarat", "SUP008", "Prime Electronics" },
                    { 109, "22, Sector 11 Business Park", null, "Gandhinagar", "Sagar Desai", new DateTime(2026, 12, 30, 0, 0, 0, 0, DateTimeKind.Utc), "techno@example.com", null, true, "9876543212", 1000m, "382010", "Gujarat", "SUP009", "Techno World Distributors" },
                    { 110, "56, Race Course Road", null, "Vadodara", "Manish Joshi", new DateTime(2026, 12, 30, 0, 0, 0, 0, DateTimeKind.Utc), "digital@example.com", null, true, "8765432111", 0m, "390007", "Gujarat", "SUP010", "Digital Electronics Hub" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 102);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 103);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 104);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 105);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 106);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 107);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 108);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 109);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 110);

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "SupplierId",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "SupplierId",
                keyValue: 102);

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "SupplierId",
                keyValue: 103);

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "SupplierId",
                keyValue: 104);

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "SupplierId",
                keyValue: 105);

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "SupplierId",
                keyValue: 106);

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "SupplierId",
                keyValue: 107);

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "SupplierId",
                keyValue: 108);

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "SupplierId",
                keyValue: 109);

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "SupplierId",
                keyValue: 110);
        }
    }
}
