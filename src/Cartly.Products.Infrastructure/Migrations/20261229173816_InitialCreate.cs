using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Cartly.Products.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    ProductID = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    ProductName = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Category = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    UnitPrice = table.Column<double>(type: "double", nullable: true),
                    QuantityInStock = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.ProductID);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductID", "Category", "ProductName", "QuantityInStock", "UnitPrice" },
                values: new object[,]
                {
                    { new Guid("1a2b3c4d-0001-4000-8000-000000000001"), "Electronics", "Wireless Mouse", 150, 25.989999999999998 },
                    { new Guid("1a2b3c4d-0002-4000-8000-000000000002"), "Electronics", "Mechanical Keyboard", 75, 89.5 },
                    { new Guid("1a2b3c4d-0003-4000-8000-000000000003"), "Furniture", "Office Chair", 20, 199.0 },
                    { new Guid("1a2b3c4d-0004-4000-8000-000000000004"), "Kitchen", "Coffee Mug", 300, 9.9900000000000002 },
                    { new Guid("1a2b3c4d-0005-4000-8000-000000000005"), "Sports", "Running Shoes", 40, 120.0 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Products");
        }
    }
}
