using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TechXPress_Api.Migrations
{
    /// <inheritdoc />
    public partial class SeedProductsData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductID", "CategoryID", "Description", "Image", "Name", "Price", "Quantity" },
                values: new object[,]
                {
                    { 11, 2, "High-performance mobile workstation for professionals.", "/assets/images/products/unsplash_wBPN8aYudjI@2x.png", "HP ZBook Firefly 15 G7 Workstation", 19850m, 15 },
                    { 12, 6, "Lightweight compact camera for everyday photography.", "/assets/images/products/unsplash_wBPN8aYudjI@2x2.png", "Digital Compact Camera", 8500m, 20 },
                    { 13, 2, "Ultra-fast performance with stunning Retina display.", "/assets/images/products/unsplash_wBPN8aYudjI@2x3.png", "Apple MacBook Pro", 45000m, 10 },
                    { 14, 6, "Professional mirrorless camera with interchangeable lens.", "/assets/images/products/unsplash_wBPN8aYudjI@2x4 (2).png", "Sony Mirrorless Camera", 32000m, 8 },
                    { 15, 5, "True wireless earbuds with active noise cancellation.", "/assets/images/products/unsplash_wBPN8aYudjI@2x5.png", "Samsung Galaxy Buds Live", 4200m, 35 },
                    { 16, 3, "Flagship smartphone with AI camera features.", "/assets/images/products/unsplash_wBPN8aYudjI@2x6.png", "Samsung Galaxy S24", 27000m, 25 },
                    { 17, 3, "Titanium design with A17 Pro chip.", "/assets/images/products/unsplash_wBPN8aYudjI@2x7.png", "Apple iPhone 15 Pro", 52000m, 12 },
                    { 18, 6, "Classic 35mm film camera for enthusiasts.", "/assets/images/products/unsplash_wBPN8aYudjI@2x8.png", "Canon Vintage Film Camera", 6500m, 5 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductID",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductID",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductID",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductID",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductID",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductID",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductID",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductID",
                keyValue: 18);
        }
    }
}
