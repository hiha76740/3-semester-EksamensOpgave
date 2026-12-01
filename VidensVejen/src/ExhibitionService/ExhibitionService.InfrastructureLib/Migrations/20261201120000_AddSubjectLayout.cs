using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ExhibitionService.InfrastructureLib.Migrations
{
    /// <summary>Adds the kiosk layout to published subjects and subject drafts.</summary>
    public partial class AddSubjectLayout : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>("Theme_Layout", "Subjects", type: "varchar(16)",
                unicode: false, maxLength: 16, nullable: false, defaultValue: "buttons");
            migrationBuilder.AddColumn<string>("Theme_Layout", "SubjectDrafts", type: "varchar(16)",
                unicode: false, maxLength: 16, nullable: false, defaultValue: "buttons");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn("Theme_Layout", "Subjects");
            migrationBuilder.DropColumn("Theme_Layout", "SubjectDrafts");
        }
    }
}
