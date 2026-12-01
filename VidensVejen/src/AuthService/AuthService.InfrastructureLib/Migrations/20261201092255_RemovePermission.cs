using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AuthService.InfrastructureLib.Migrations
{
    /// <inheritdoc />
    public partial class RemovePermission : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("e48eb056-2c92-4642-90a9-dd685edb7222"));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Permissions",
                columns: new[] { "Id", "Name" },
                values: new object[] { new Guid("e48eb056-2c92-4642-90a9-dd685edb7222"), "Image.Upload" });
        }
    }
}
