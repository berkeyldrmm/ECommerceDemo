using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ECommerceDemo.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddDefaultWarehouse : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Warehouses",
                columns: new[] { "Id", "CreatedAt", "IsDefault", "Location", "MapsUrl", "Name", "UpdatedAt" },
                values: new object[] { new Guid("6d612cad-caaa-4372-a258-adf49adc7ad5"), new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "Address", "https://maps.google.com/", "Warehouse A (Default)", new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Warehouses",
                keyColumn: "Id",
                keyValue: new Guid("6d612cad-caaa-4372-a258-adf49adc7ad5"));
        }
    }
}
