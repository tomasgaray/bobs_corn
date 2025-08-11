using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BobCorn.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class changePriceType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Item",
                keyColumn: "ItemId",
                keyValue: new Guid("590692a3-89ef-48a4-86ad-6d64cdc1f8ec"));

            migrationBuilder.AlterColumn<decimal>(
                name: "Price",
                table: "Item",
                type: "TEXT",
                nullable: false,
                oldClrType: typeof(double),
                oldType: "REAL");

            migrationBuilder.InsertData(
                table: "Item",
                columns: new[] { "ItemId", "Name", "PhotoUrl", "Price" },
                values: new object[] { new Guid("9483b063-76c2-4466-91e1-fc1ec1978fe7"), "Corn", "https://www.shutterstock.com/image-photo/fresh-corn-isolated-on-white-600nw-2567133877.jpg", 0.5m });

            migrationBuilder.CreateIndex(
                name: "IX_Client_Email",
                table: "Client",
                column: "Email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Client_Email",
                table: "Client");

            migrationBuilder.DeleteData(
                table: "Item",
                keyColumn: "ItemId",
                keyValue: new Guid("9483b063-76c2-4466-91e1-fc1ec1978fe7"));

            migrationBuilder.AlterColumn<double>(
                name: "Price",
                table: "Item",
                type: "REAL",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "TEXT");

            migrationBuilder.InsertData(
                table: "Item",
                columns: new[] { "ItemId", "Name", "PhotoUrl", "Price" },
                values: new object[] { new Guid("590692a3-89ef-48a4-86ad-6d64cdc1f8ec"), "Corn", "https://www.shutterstock.com/image-photo/fresh-corn-isolated-on-white-600nw-2567133877.jpg", 0.5 });
        }
    }
}
