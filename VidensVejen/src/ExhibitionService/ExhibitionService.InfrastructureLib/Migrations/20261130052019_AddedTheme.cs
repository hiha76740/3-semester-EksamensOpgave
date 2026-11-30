using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ExhibitionService.InfrastructureLib.Migrations
{
    /// <inheritdoc />
    public partial class AddedTheme : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ThemeImageId",
                table: "Exhibitions");

            migrationBuilder.AddColumn<string>(
                name: "Theme_ButtonColor",
                table: "Subjects",
                type: "varchar(7)",
                unicode: false,
                maxLength: 7,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Theme_TextColor",
                table: "Subjects",
                type: "varchar(7)",
                unicode: false,
                maxLength: 7,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Theme_ButtonColor",
                table: "SubjectDrafts",
                type: "varchar(7)",
                unicode: false,
                maxLength: 7,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Theme_TextColor",
                table: "SubjectDrafts",
                type: "varchar(7)",
                unicode: false,
                maxLength: 7,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Theme",
                table: "Exhibitions",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "{}");

            migrationBuilder.AddColumn<string>(
                name: "Theme",
                table: "ExhibitionDrafts",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "{}");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Theme_ButtonColor",
                table: "Subjects");

            migrationBuilder.DropColumn(
                name: "Theme_TextColor",
                table: "Subjects");

            migrationBuilder.DropColumn(
                name: "Theme_ButtonColor",
                table: "SubjectDrafts");

            migrationBuilder.DropColumn(
                name: "Theme_TextColor",
                table: "SubjectDrafts");

            migrationBuilder.DropColumn(
                name: "Theme",
                table: "Exhibitions");

            migrationBuilder.DropColumn(
                name: "Theme",
                table: "ExhibitionDrafts");

            migrationBuilder.AddColumn<Guid>(
                name: "ThemeImageId",
                table: "Exhibitions",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));
        }
    }
}
