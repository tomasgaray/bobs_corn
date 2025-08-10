using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BobCorn.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RenameColumnUserNameToEmail : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Item",
                keyColumn: "ItemId",
                keyValue: new Guid("fdda8891-e04b-443b-aac1-63a6cc845df0"));

            migrationBuilder.RenameColumn(
                name: "UserName",
                table: "Client",
                newName: "Email");

            migrationBuilder.InsertData(
                table: "Item",
                columns: new[] { "ItemId", "Name", "PhotoUrl", "Price" },
                values: new object[] { new Guid("590692a3-89ef-48a4-86ad-6d64cdc1f8ec"), "Corn", "https://www.shutterstock.com/image-photo/fresh-corn-isolated-on-white-600nw-2567133877.jpg", 0.5 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Item",
                keyColumn: "ItemId",
                keyValue: new Guid("590692a3-89ef-48a4-86ad-6d64cdc1f8ec"));

            migrationBuilder.RenameColumn(
                name: "Email",
                table: "Client",
                newName: "UserName");

            migrationBuilder.InsertData(
                table: "Item",
                columns: new[] { "ItemId", "Name", "PhotoUrl", "Price" },
                values: new object[] { new Guid("fdda8891-e04b-443b-aac1-63a6cc845df0"), "Corn", "https://www.shutterstock.com/image-photo/fresh-corn-isolated-on-white-600nw-2567133877.jpg", 0.5 });
        }
    }
}
